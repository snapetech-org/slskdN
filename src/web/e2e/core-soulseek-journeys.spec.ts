// <copyright file="core-soulseek-journeys.spec.ts" company="slskdN Team">
// Copyright (c) slskdN Team. All rights reserved.
// </copyright>

import { createHash, randomBytes } from 'node:crypto';
import * as dgram from 'node:dgram';
import * as fs from 'node:fs/promises';
import * as http from 'node:http';
import * as net from 'node:net';
import * as os from 'node:os';
import * as path from 'node:path';
import * as YAML from 'yaml';
import { LatencyTcpProxy } from './harness/LatencyTcpProxy';
import { MultiPeerHarness } from './harness/MultiPeerHarness';
import { SoulseekPrivateMessageIdProxy } from './harness/SoulseekPrivateMessageIdProxy';
import { login, requestShareScan, waitForHealth } from './helpers';
import {
  expect,
  test,
  type APIRequestContext,
  type Page,
} from '@playwright/test';

type TestNode = ReturnType<MultiPeerHarness['getNode']>;

// Only the controlled local peer fixture calls this helper. Never capture login or configuration.
async function captureTask(page: Page, task: string) {
  const revision = process.env.GITHUB_SHA;
  if (!revision || !/^[a-f0-9]{40}$/.test(revision)) return;
  const previous = page.viewportSize();
  if (!previous) throw new Error('Expected a fixed viewport');
  try {
    for (const width of [320, 1366]) {
      await page.setViewportSize({ width, height: width === 320 ? 800 : 900 });
      await page.mouse.move(2, width === 320 ? 797 : 897);
      await page.evaluate(() => document.fonts.ready.then(() => undefined));
      await expect(page.locator('.ui.popup.visible')).toHaveCount(0);
      await page.screenshot({
        animations: 'disabled',
        path: path.join('task-screens', revision, task + '-' + width + '.png'),
      });
    }
  } finally {
    await page.setViewportSize(previous);
  }
}

const coverFixturePath = path.resolve(
  process.cwd(),
  '..',
  '..',
  'test-data',
  'slskdn-test-fixtures',
  'music',
  'open_goldberg',
  'cover.jpg',
);
const musicFixtureDirectory = path.dirname(path.dirname(coverFixturePath));

interface FixturePermission {
  path: string;
  mode: number;
}

async function collectFixturePermissions(root: string): Promise<FixturePermission[]> {
  const permissions: FixturePermission[] = [];
  const visit = async (directory: string): Promise<void> => {
    const names = (await fs.readdir(directory)).sort();
    for (const name of names) {
      const childPath = path.join(directory, name);
      const stat = await fs.lstat(childPath);
      if (stat.isSymbolicLink()) {
        throw new Error(`Unexpected symbolic link in read-only fixture: ${childPath}`);
      }

      permissions.push({ path: childPath, mode: stat.mode & 0o777 });
      if (stat.isDirectory()) await visit(childPath);
      else if (!stat.isFile()) throw new Error(`Unsupported fixture entry: ${childPath}`);
    }
  };

  const rootStat = await fs.lstat(root);
  if (rootStat.isSymbolicLink() || !rootStat.isDirectory()) {
    throw new Error(`Expected a real fixture directory: ${root}`);
  }
  permissions.push({ path: root, mode: rootStat.mode & 0o777 });
  await visit(root);
  return permissions;
}

async function makeFixtureTreeReadOnly(root: string): Promise<FixturePermission[]> {
  const permissions = await collectFixturePermissions(root);
  const locked: FixturePermission[] = [];
  try {
    for (const entry of permissions) {
      await fs.chmod(entry.path, entry.mode & ~0o222);
      locked.push(entry);
    }
  } catch (error) {
    for (const entry of locked) await fs.chmod(entry.path, entry.mode);
    throw error;
  }
  return permissions;
}

async function restoreFixturePermissions(permissions: FixturePermission[]): Promise<void> {
  let firstError: unknown;
  for (const entry of permissions) {
    try {
      await fs.chmod(entry.path, entry.mode);
    } catch (error) {
      firstError ??= error;
    }
  }
  if (firstError) throw firstError;
}

async function snapshotFixtureTree(root: string): Promise<string> {
  const entries = await collectFixturePermissions(root);
  const snapshot = [] as Array<{ path: string; mode: number; size: number; sha256: string | null }>;
  for (const entry of entries) {
    const stat = await fs.lstat(entry.path);
    const sha256 = stat.isFile()
      ? createHash('sha256').update(await fs.readFile(entry.path)).digest('hex')
      : null;
    snapshot.push({
      path: path.relative(root, entry.path) || '.',
      mode: stat.mode & 0o777,
      size: stat.size,
      sha256,
    });
  }
  return JSON.stringify(snapshot);
}

async function findFreePort(): Promise<number> {
  return new Promise((resolve, reject) => {
    const server = net.createServer();
    server.once('error', reject);
    server.listen(0, '127.0.0.1', () => {
      const address = server.address();
      if (!address || typeof address === 'string') {
        server.close(() => reject(new Error('Could not allocate a Soulseek test port.')));
        return;
      }

      server.close((error) => error ? reject(error) : resolve(address.port));
    });
  });
}

type LoopbackDhtRouter = {
  readonly endpoint: string;
  readonly packetCount: number;
  close(): Promise<void>;
};

async function startLoopbackDhtRouter(): Promise<LoopbackDhtRouter> {
  const socket = dgram.createSocket('udp4');
  let packetCount = 0;
  socket.on('message', () => {
    packetCount += 1;
  });
  await new Promise<void>((resolve, reject) => {
    socket.once('error', reject);
    socket.bind(0, '127.0.0.1', resolve);
  });
  const address = socket.address();
  if (typeof address === 'string') {
    socket.close();
    throw new Error('Could not allocate a loopback DHT router endpoint.');
  }

  return {
    endpoint: '127.0.0.1:' + address.port,
    get packetCount() {
      return packetCount;
    },
    close: () => new Promise<void>((resolve) => socket.close(resolve)),
  };
}

async function waitForDhtStatus(
  request: APIRequestContext,
  node: TestNode,
  token: string,
  expected: { enabled: boolean; lanOnly: boolean },
): Promise<void> {
  await expect.poll(async () => {
    try {
      const response = await request.get(node.apiUrl + '/api/v0/dht/status', {
        headers: { Authorization: 'Bearer ' + token },
      });
      if (!response.ok()) return null;
      const status = await response.json() as { isEnabled?: boolean; lanOnly?: boolean };
      return {
        enabled: status.isEnabled === true,
        lanOnly: status.lanOnly === true,
      };
    } catch {
      return null;
    }
  }, { intervals: [250, 500, 1_000], timeout: 90_000 }).toEqual(expected);
}

async function setDhtPolicyAndRestart(
  page: Page,
  request: APIRequestContext,
  node: TestNode,
  enabled: boolean,
  lanOnly: boolean,
): Promise<string> {
  await page.goto(node.nodeCfg.baseUrl + '/system/policies#dht', {
    waitUntil: 'domcontentloaded',
  });
  const enabledControl = page.getByRole('checkbox', { name: 'Enable DHT rendezvous', exact: true });
  const lanOnlyControl = page.getByRole('checkbox', { name: 'Disable public DHT discovery', exact: true });
  const enabledLabel = page.getByText('Enable DHT rendezvous', { exact: true });
  const lanOnlyLabel = page.getByText('Skip public DHT discovery', { exact: true });
  await expect(enabledLabel).toBeVisible();
  await expect(lanOnlyLabel).toBeVisible();
  if (await enabledControl.isChecked() !== enabled) {
    await enabledLabel.click();
  }
  if (await lanOnlyControl.isChecked() !== lanOnly) {
    await lanOnlyLabel.click();
  }
  if (enabled) await expect(enabledControl).toBeChecked();
  else await expect(enabledControl).not.toBeChecked();
  if (lanOnly) await expect(lanOnlyControl).toBeChecked();
  else await expect(lanOnlyControl).not.toBeChecked();

  let saveButton = page.getByRole('button', { name: 'Save DHT', exact: true });
  if (await saveButton.count() === 0) {
    saveButton = page.getByRole('button', { name: 'Save YAML', exact: true });
  }
  await expect(saveButton).toBeEnabled();
  // On the first transition, keep an independent, dirty form open at the old values.
  const stale = enabled && lanOnly ? await page.context().newPage() : null;
  if (stale) {
    await stale.goto(page.url(), { waitUntil: 'domcontentloaded' });
    await stale.getByText('Enable DHT rendezvous', { exact: true }).click();
    await expect(stale.getByRole('checkbox', { name: 'Enable DHT rendezvous', exact: true })).not.toBeChecked();
  }
  const saveName = await saveButton.innerText();
  const policySaved = page.waitForResponse((response) =>
    new URL(response.url()).pathname === '/api/v0/options/dht-policy' &&
    response.request().method() === 'PUT',
  );
  await saveButton.click();
  const saveResponse = await policySaved;
  const saveBody = await saveResponse.text();
  expect(saveResponse.status(), saveBody).toBe(200);
  expect((JSON.parse(saveBody) as { restartRequired?: boolean }).restartRequired).toBe(true);

  if (stale) {
    const conflict = stale.waitForResponse((response) =>
      new URL(response.url()).pathname === '/api/v0/options/dht-policy' &&
      response.request().method() === 'PUT',
    );
    await stale.getByRole('button', { name: saveName, exact: true }).click();
    expect((await conflict).status()).toBe(409);
    await expect(stale.getByText('Settings changed. Reload the page before saving again.', { exact: true })).toBeVisible();
    await stale.close();
  }

  const savedOptions = YAML.parse(
    await fs.readFile(path.join(node.getAppDir(), 'config', 'slskd.yml'), 'utf8'),
  ) as { dht?: { enabled?: boolean; lan_only?: boolean } };
  expect(savedOptions.dht?.enabled).toBe(enabled);
  expect(savedOptions.dht?.lan_only).toBe(lanOnly);

  node.setDhtPolicyForNextStart(enabled, lanOnly);
  await node.restart();
  await waitForHealth(request, node.nodeCfg.baseUrl);
  let restartedToken = '';
  await expect.poll(async () => {
    try {
      const token = await authenticate(request, node);
      const response = await request.get(node.apiUrl + '/api/v0/dht/status', {
        headers: { Authorization: 'Bearer ' + token },
      });
      if (!response.ok()) return null;
      const status = await response.json() as { isEnabled?: boolean; lanOnly?: boolean };
      const current = {
        enabled: status.isEnabled === true,
        lanOnly: status.lanOnly === true,
      };
      if (current.enabled === enabled && current.lanOnly === lanOnly) {
        restartedToken = token;
      }
      return current;
    } catch {
      return null;
    }
  }, { intervals: [250, 500, 1_000], timeout: 90_000 }).toEqual({ enabled, lanOnly });
  await waitForSoulseekLogin(request, node, restartedToken);
  // The application restart can rotate an ephemeral JWT signing key. Re-enter
  // through the UI so subsequent policy changes use a fresh browser token.
  await page.evaluate(() => {
    localStorage.removeItem('slskd-token');
    sessionStorage.removeItem('slskd-token');
  });
  await login(page, node.nodeCfg);
  return restartedToken;
}

async function downloadSharedFileThroughUi(
  page: Page,
  request: APIRequestContext,
  host: TestNode,
  client: TestNode,
  hostToken: string,
  clientToken: string,
  filename: string,
  sourcePath: string,
  baseUrl = client.nodeCfg.baseUrl,
  duringDownload?: (bytes: number) => Promise<void>,
): Promise<void> {
  const source = await fs.readFile(sourcePath);
  await page.goto(baseUrl + '/searches', {
    waitUntil: 'domcontentloaded',
  });
  const searchInput = page.getByTestId('search-input');
  await expect(searchInput).toBeEnabled({ timeout: 30_000 });
  await searchInput.fill(filename);
  const searchCreated = page.waitForResponse((response) =>
    new URL(response.url()).pathname === '/api/v0/searches' &&
    response.request().method() === 'POST',
  );
  await searchInput.press('Enter');
  const searchResponse = await searchCreated;
  expect(searchResponse.ok(), await searchResponse.text()).toBe(true);
  await expect(page).toHaveURL(/\/searches\/[^/]+$/);
  await page.getByRole('textbox').fill('');

  const peerResult = page.locator('.result-card').filter({ hasText: host.nodeCfg.username });
  await expect(peerResult).toBeVisible({ timeout: 60_000 });
  const fileRow = peerResult.locator('.filelist-table tbody tr').filter({ hasText: filename });
  await expect(fileRow).toBeVisible();
  const selection = fileRow.getByRole('checkbox', { name: filename });
  await selection.focus();
  await page.keyboard.press('Space');
  await expect(selection).toBeChecked();
  await peerResult.getByRole('button', { name: 'Download', exact: true }).click();

  const readDownload = async () => {
    const response = await request.get(client.apiUrl + '/api/v0/transfers/downloads', {
      headers: { Authorization: 'Bearer ' + clientToken },
    });
    if (!response.ok()) return undefined;
    const transfers = await response.json() as Array<{
      directories?: Array<{ files?: Array<{
        id?: string;
        bytesTransferred?: number;
        filename?: string;
        localFilename?: string;
        state?: string;
      }> }>;
      username?: string;
    }>;
    const matches = transfers.find((user) => user.username === host.nodeCfg.username)
      ?.directories?.flatMap((directory) => directory.files ?? [])
      .filter((file) => file.filename?.includes(filename)) ?? [];
    const successes = matches.filter((file) => file.state === 'Completed, Succeeded');
    expect(successes.length).toBeLessThanOrEqual(1);
    return successes[0] ?? matches.find((file) => !file.state?.includes('Completed')) ?? matches[0];
  };

  let interruptedId: string | undefined;
  let progress = 0;
  if (duringDownload) {
    await expect.poll(async () => {
      const file = await readDownload();
      progress = Number(file?.bytesTransferred);
      interruptedId = file?.id;
      return file?.state === 'InProgress' && progress > 0 && progress < source.length;
    }, { intervals: [250, 500], timeout: 30_000 }).toBe(true);
    expect(interruptedId).toBeTruthy();
    await duringDownload(progress);
  }

  let localFilename = '';
  let reportedProgress = false;
  let lastState = '';
  await expect.poll(async () => {
    const file = await readDownload();
    if (duringDownload && file?.state && lastState !== file.state) {
      lastState = file.state;
      console.log(JSON.stringify({ downloadState: lastState, bytes: file.bytesTransferred }));
    }
    // Require the original transfer to advance across the outage, without
    // re-enqueueing it or accepting a later replacement download.
    if (duringDownload && file) {
      expect(file.id).toBe(interruptedId);
      if (!reportedProgress && Number(file.bytesTransferred) > progress) {
        reportedProgress = true;
        console.log(JSON.stringify({ bytesBeforeOutage: progress, bytesAfterRecovery: file.bytesTransferred }));
      }
    }
    if (file?.state !== 'Completed, Succeeded' ||
        Number(file.bytesTransferred) !== source.length || !file.localFilename) return false;
    localFilename = file.localFilename;
    return true;
  }, { intervals: [250, 500, 1_000], timeout: 90_000 }).toBe(true);
  if (duringDownload) expect(reportedProgress).toBe(true);
  expect((await fs.readFile(localFilename)).equals(source)).toBe(true);

  await expect.poll(async () => {
    const response = await request.get(
      host.apiUrl + '/api/v0/transfers/uploads?includeRemoved=true',
      { headers: { Authorization: 'Bearer ' + hostToken } },
    );
    if (!response.ok()) return false;
    const uploads = await response.json() as Array<{
      username: string;
      directories: Array<{ files: Array<{
        filename: string;
        state: string;
        bytesTransferred: number;
      }> }>;
    }>;
    return uploads.some((user) =>
      user.username === client.nodeCfg.username &&
      user.directories.some((directory) => directory.files.some((file) =>
        file.filename.includes(filename) &&
        file.state === 'Completed, Succeeded' &&
        Number(file.bytesTransferred) === source.length,
      )),
    );
  }, { intervals: [250, 500, 1_000], timeout: 30_000 }).toBe(true);
}

async function stopNodeViaApi(node: TestNode): Promise<void> {
  try {
    const session = await fetch(node.apiUrl + '/api/v0/session', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        password: node.nodeCfg.password,
        username: node.nodeCfg.username,
      }),
    });
    if (!session.ok) return;
    const body = await session.json() as { token: string };
    await fetch(node.apiUrl + '/api/v0/application', {
      method: 'DELETE',
      headers: { Authorization: 'Bearer ' + body.token },
    });
    for (let attempt = 0; attempt < 50; attempt += 1) {
      try {
        const health = await fetch(node.nodeCfg.baseUrl + '/health');
        if (!health.ok) return;
      } catch {
        return;
      }
      await new Promise((resolve) => setTimeout(resolve, 100));
    }
  } catch {
    // The harness also kills the original process if graceful shutdown is unavailable.
  }
}

async function authenticate(
  request: APIRequestContext,
  node: TestNode,
): Promise<string> {
  const response = await request.post(`${node.apiUrl}/api/v0/session`, {
    data: {
      password: node.nodeCfg.password,
      username: node.nodeCfg.username,
    },
  });
  const body = await response.text();
  expect(response.ok(), body).toBe(true);
  return (JSON.parse(body) as { token: string }).token;
}

async function waitForSoulseekLogin(
  request: APIRequestContext,
  node: TestNode,
  token: string,
): Promise<void> {
  await expect.poll(async () => {
    const response = await request.get(`${node.apiUrl}/api/v0/server`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (!response.ok()) return false;
    const state = (await response.json()) as { isLoggedIn?: boolean };
    return state.isLoggedIn === true;
  }, { intervals: [250, 500, 1_000], timeout: 90_000 }).toBe(true);
}

async function waitForShareScanIdle(
  request: APIRequestContext,
  node: TestNode,
  token: string,
): Promise<void> {
  await expect.poll(async () => {
    const response = await request.get(`${node.apiUrl}/api/v0/application`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (!response.ok()) return false;
    const state = (await response.json()) as {
      shares?: { ready?: boolean; scanPending?: boolean; scanning?: boolean };
    };
    return state.shares?.ready === true && state.shares.scanPending === false && !state.shares.scanning;
  }, { intervals: [250, 500, 1_000], timeout: 30_000 }).toBe(true);
}

function getLoopbackSoulseekEndpoint(): { address: '127.0.0.1'; port: number } {
  const address = process.env.SLSKDN_E2E_SOULSEEK_ADDRESS;
  const port = Number(process.env.SLSKDN_E2E_SOULSEEK_PORT);
  if (
    address !== '127.0.0.1' ||
    !Number.isInteger(port) ||
    port < 1024 ||
    port > 65535
  ) {
    throw new Error(
      'Refusing to start core journey nodes without a valid loopback Soulseek endpoint.',
    );
  }

  return { address, port };
}

async function openDirectMessage(page: Page, username: string): Promise<void> {
  const section = page
    .locator('.msgv2-tree-section')
    .filter({ hasText: 'Soulseek · DMs' });
  const sectionToggle = section.locator('.msgv2-tree-section-head');
  if (await sectionToggle.getAttribute('aria-expanded') === 'false') {
    await sectionToggle.click();
  }

  await section.getByRole('button', { name: 'Start a direct message' }).click();
  await page.getByPlaceholder('username').fill(username);
  await section.getByRole('button', { name: 'DM', exact: true }).click();
  await expect(page.getByRole('textbox', { name: `Message @${username}` }))
    .toBeVisible();
}

test.skip(
  process.env.RUN_CORE_SOULSEEK_JOURNEYS !== '1',
  'Run with scripts/test-core-soulseek-journeys.sh and the loopback Soulfind fixture.',
);

test.describe.configure({ mode: 'serial' });
test.setTimeout(180_000);
test.use({ serviceWorkers: 'block' });

test('flushes delayed HTTP data when the upstream closes after the response', async () => {
  const server = http.createServer((_request, response) => {
    response.setHeader('Connection', 'close');
    response.end('finished');
  });
  await new Promise<void>((resolve, reject) => {
    server.once('error', reject);
    server.listen(0, '127.0.0.1', resolve);
  });
  try {
    const address = server.address();
    if (!address || typeof address === 'string') throw new Error('Missing HTTP port');
    const delay = new LatencyTcpProxy(address.port, 15);
    try {
      const response = await fetch('http://127.0.0.1:' + await delay.start(), {
        signal: AbortSignal.timeout(5000),
      });
      expect(await response.text()).toBe('finished');
    } finally {
      await delay.close();
    }
  } finally {
    await new Promise<void>((resolve) => server.close(() => resolve()));
  }
});

test.describe('core Soulseek user journeys against loopback Soulfind', () => {
  const harness = new MultiPeerHarness();
  let sharedFilePath = '';
  let excludedFixtureDirectory = '';
  let lifecycleFixtureDirectory = '';
  let lifecycleFolderName = '';
  let lifecycleFolderPath = '';
  let lifecycleFilename = '';
  let lifecycleFilePath = '';
  let sharedFilename = '';
  let excludedFilename = '';
  let readOnlyFixturePermissions: FixturePermission[] = [];
  let fixtureBeforeReadOnly = '';
  let host: TestNode;
  let client: TestNode;
  let hostStarted = false;
  let publicDhtRouter: LoopbackDhtRouter | null = null;
  let lanTransferFilename = '';
  let lanTransferPath = '';
  let disabledTransferFilename = '';
  let disabledTransferPath = '';
  const reconnectFiles = ['before', 'after'].map((stage) =>
    ['slskdn-reconnect', stage, process.pid, Date.now()].join('-') + '.txt');
  let soulseekProxy: SoulseekPrivateMessageIdProxy | null = null;

  test.beforeAll(async () => {
    const soulseekEndpoint = getLoopbackSoulseekEndpoint();
    soulseekProxy = new SoulseekPrivateMessageIdProxy(soulseekEndpoint.port);
    const proxyPort = await soulseekProxy.start();
    sharedFilename = ['slskdn-e2e-journey', process.pid, Date.now()].join('-') + '.jpg';
    sharedFilePath = path.join(musicFixtureDirectory, sharedFilename);
    await fs.copyFile(coverFixturePath, sharedFilePath);
    excludedFilename = ['slskdn-e2e-excluded', process.pid, Date.now()].join('-') + '.txt';
    excludedFixtureDirectory = path.join(
      musicFixtureDirectory,
      ['slskdn-e2e-excluded', process.pid, Date.now()].join('-'),
    );
    await fs.mkdir(excludedFixtureDirectory, { recursive: true });
    await fs.writeFile(path.join(excludedFixtureDirectory, excludedFilename), 'excluded fixture');
    lifecycleFixtureDirectory = await fs.mkdtemp(path.join(os.tmpdir(), 'slskdn-e2e-share-lifecycle-'));
    lifecycleFolderName = ['before-rescan', process.pid, Date.now()].join('-');
    lifecycleFolderPath = path.join(lifecycleFixtureDirectory, lifecycleFolderName);
    await fs.mkdir(lifecycleFolderPath);
    lifecycleFilename = ['slskdn-e2e-cache-before-rescan', process.pid, Date.now()].join('-') + '.txt';
    lifecycleFilePath = path.join(lifecycleFolderPath, lifecycleFilename);
    await fs.writeFile(lifecycleFilePath, 'after folder rescan');
    lanTransferFilename = ['slskdn-e2e-dht-lan', process.pid, Date.now()].join('-') + '.txt';
    lanTransferPath = path.join(lifecycleFolderPath, lanTransferFilename);
    await fs.writeFile(lanTransferPath, 'ordinary Soulseek transfer while DHT is LAN-only');
    disabledTransferFilename = ['slskdn-e2e-dht-disabled', process.pid, Date.now()].join('-') + '.txt';
    disabledTransferPath = path.join(lifecycleFolderPath, disabledTransferFilename);
    await fs.writeFile(disabledTransferPath, 'ordinary Soulseek transfer while DHT is disabled');

    for (const filename of reconnectFiles) {
      // Keep the first download active across the controlled outage at 512 KiB/s.
      const contents = filename === reconnectFiles[0]
        ? randomBytes(4 * 1024 * 1024)
        : 'reconnect transfer ' + filename;
      await fs.writeFile(path.join(lifecycleFolderPath, filename), contents);
    }

    const hostPort = await findFreePort();
    let clientPort = await findFreePort();
    while (clientPort === hostPort) clientPort = await findFreePort();

    const controlledRouter = await startLoopbackDhtRouter();
    publicDhtRouter = controlledRouter;
    host = await harness.startNode(
      'A',
      'test-data/slskdn-test-fixtures/music',
      {
        noConnect: false,
        radioMesh: true,
        dhtEnabled: true,
        dhtLanOnly: false,
        dhtBootstrapRouters: [controlledRouter.endpoint],
        scenePodBridge: false,
        shareEntries: [
          `[Journey]${musicFixtureDirectory}`,
          `-${excludedFixtureDirectory}`,
          `[Lifecycle]${lifecycleFixtureDirectory}`,
        ],
        soulseekServerAddress: soulseekEndpoint.address,
        soulseekServerPort: proxyPort,
        soulseekEndpointOverrides: { nodeB: clientPort },
        soulseekListenPort: hostPort,
        uploadLimitKiB: 512,
      },
    );
    hostStarted = true;
    client = await harness.startNode('B', [], {
      noConnect: false,
      radioMesh: true,
      dhtEnabled: true,
      dhtLanOnly: true,
      dhtBootstrapRouters: [],
      scenePodBridge: false,
      soulseekServerAddress: soulseekEndpoint.address,
      soulseekServerPort: proxyPort,
      soulseekEndpointOverrides: { nodeA: hostPort },
      soulseekListenPort: clientPort,
    });
  });

  test.afterAll(async () => {
    try {
      if (hostStarted) await stopNodeViaApi(host);
      await harness.stopAll();
    } finally {
      try {
        await soulseekProxy?.close();
      } finally {
        try {
          await publicDhtRouter?.close();
        } finally {
          try {
            if (readOnlyFixturePermissions.length > 0) {
              await restoreFixturePermissions(readOnlyFixturePermissions);
              readOnlyFixturePermissions = [];
              expect(await snapshotFixtureTree(musicFixtureDirectory)).toBe(fixtureBeforeReadOnly);
            }
          } finally {
            if (sharedFilePath) {
              await fs.rm(sharedFilePath, { force: true });
            }
            if (excludedFixtureDirectory) {
              await fs.rm(excludedFixtureDirectory, { force: true, recursive: true });
            }
            if (lifecycleFixtureDirectory) {
              await fs.rm(lifecycleFixtureDirectory, { force: true, recursive: true });
            }
          }
        }
      }
    }
  });

  test('searches a local peer, downloads a selected result, and verifies the file', async ({
    browser,
    request,
  }) => {
    test.skip(
      typeof process.getuid !== 'function' || process.getuid() === 0,
      'The read-only collection check requires an unprivileged Unix test process.',
    );

    fixtureBeforeReadOnly = await snapshotFixtureTree(musicFixtureDirectory);
    readOnlyFixturePermissions = await makeFixtureTreeReadOnly(musicFixtureDirectory);
    await waitForHealth(request, host.nodeCfg.baseUrl);
    await waitForHealth(request, client.nodeCfg.baseUrl);
    const [hostToken, clientToken] = await Promise.all([
      authenticate(request, host),
      authenticate(request, client),
    ]);
    await Promise.all([
      waitForSoulseekLogin(request, host, hostToken),
      waitForSoulseekLogin(request, client, clientToken),
    ]);

    await requestShareScan(request, host.apiUrl, { Authorization: `Bearer ${hostToken}` });
    await waitForShareScanIdle(request, host, hostToken);

    const meshConnection = await request.post(
      `${client.apiUrl}/api/v0/overlay/connect`,
      {
        headers: { Authorization: `Bearer ${clientToken}` },
        data: { address: '127.0.0.1', port: host.getOverlayPort() },
      },
    );
    const meshConnectionBody = await meshConnection.text();
    expect(meshConnection.ok(), meshConnectionBody).toBe(true);
    expect(meshConnectionBody).toContain('"connected":true');

    const hostBrowse = await request.get(
      `${client.apiUrl}/api/v0/users/${encodeURIComponent(host.nodeCfg.username)}/browse`,
      { headers: { Authorization: `Bearer ${clientToken}` } },
    );
    const hostBrowseBody = await hostBrowse.text();
    expect(hostBrowse.ok(), hostBrowseBody).toBe(true);
    expect(hostBrowseBody).toContain(sharedFilename);
    expect(hostBrowseBody).toContain(lifecycleFilename);
    expect(hostBrowseBody).toContain('Lifecycle');
    expect(hostBrowseBody).not.toContain(excludedFilename);

    const context = await browser.newContext({
      viewport: { height: 800, width: 320 },
    });
    const page = await context.newPage();
    try {
      await login(page, client.nodeCfg);
      const setupStarted = Date.now();
      const configPath = path.join(client.getAppDir(), 'config', 'slskd.yml');
      const configBefore = await fs.readFile(configPath);
      await page.goto(client.nodeCfg.baseUrl + '/dashboard', { waitUntil: 'domcontentloaded' });
      const prompt = page.getByTestId('dashboard-setup');
      await prompt.getByRole('button', { name: 'Open setup health check' }).click();
      await expect(page.getByRole('button', { name: 'Storage Review' })).toBeVisible();
      await page.getByRole('button', { name: 'Close setup health check' }).click();
      await prompt.getByRole('link', { name: 'Navigation' }).click();
      await page.getByText('Compact View', { exact: true }).click();
      await page.getByRole('button', { name: 'Save Local Preferences' }).click();
      await expect(page.getByTestId('nav-settings')).toBeVisible();
      await page.reload({ waitUntil: 'domcontentloaded' });
      await expect(page.getByTestId('nav-group-transfers')).toBeVisible();
      await expect(page.getByTestId('nav-group-discover')).toHaveCount(0);
      await expect(page.getByText('Experience Preferences', { exact: true })).toBeVisible();
      await captureTask(page, 'preferences');
      expect((await fs.readFile(configPath)).equals(configBefore)).toBe(true);
      const searchStarted = Date.now();
      await page.getByTestId('nav-search').click();
      expect(await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth))
        .toBe(false);

      const searchInput = page.getByTestId('search-input');
      await expect(searchInput).toBeEnabled({ timeout: 30_000 });
      await searchInput.fill(sharedFilename);
      const searchCreated = page.waitForResponse((response) =>
        new URL(response.url()).pathname === '/api/v0/searches' &&
        response.request().method() === 'POST',
      );
      await searchInput.press('Enter');
      const searchResponse = await searchCreated;
      expect(searchResponse.ok(), await searchResponse.text()).toBe(true);
      await expect(page).toHaveURL(/\/searches\/[^/]+$/);

      // The default filter deliberately hides small files and sparse folders.
      // Clear it so this small local fixture can exercise the regular result UI.
      await page.getByRole('textbox').fill('');

      const peerResult = page
        .locator('.result-card')
        .filter({ hasText: host.nodeCfg.username });
      await expect(peerResult).toBeVisible({ timeout: 60_000 });
      expect(await page.evaluate(() => document.documentElement.scrollWidth > window.innerWidth))
        .toBe(false);
      const fileRow = peerResult
        .locator('.filelist-table tbody tr')
        .filter({ hasText: sharedFilename });
      await expect(fileRow).toBeVisible();
      const fileSelection = fileRow.getByRole('checkbox', {
        name: sharedFilename,
      });
      await fileSelection.focus();
      await page.keyboard.press('Space');
      await expect(fileSelection).toBeChecked();
      await captureTask(page, 'search');
      const downloadStarted = Date.now();
      await peerResult.getByRole('button', { name: 'Download', exact: true }).click();

      const source = await fs.readFile(
        coverFixturePath,
      );
      let localFilename = '';
      await expect.poll(async () => {
        const response = await request.get(
          `${client.apiUrl}/api/v0/transfers/downloads`,
          { headers: { Authorization: `Bearer ${clientToken}` } },
        );
        if (!response.ok()) return false;
        const transfers = (await response.json()) as Array<{
          directories?: Array<{
            files?: Array<{
              bytesTransferred?: number;
              filename?: string;
              localFilename?: string;
              state?: string;
            }>;
          }>;
          username?: string;
        }>;
        return transfers.some((user) =>
          user.username === host.nodeCfg.username &&
          user.directories?.some((directory) =>
            directory.files?.some((file) => {
              if (
                !file.filename?.includes(sharedFilename) ||
                file.state !== 'Completed, Succeeded' ||
                Number(file.bytesTransferred) < source.length ||
                !file.localFilename
              ) {
                return false;
              }

              localFilename = file.localFilename;
              return true;
            }),
          ),
        );
      }, { intervals: [250, 500, 1_000], timeout: 90_000 }).toBe(true);

      const downloaded = await fs.readFile(localFilename);
      expect(downloaded.equals(source)).toBe(true);
      const verified = Date.now();
      console.log(JSON.stringify({
        state: 'compact-first-transfer',
        setupMs: searchStarted - setupStarted,
        searchToVerifiedMs: verified - searchStarted,
        downloadToVerifiedMs: verified - downloadStarted,
        bytes: downloaded.length,
      }));
      const relativeDownloadPath = path.relative(musicFixtureDirectory, path.resolve(localFilename));
      expect(
        relativeDownloadPath === '..' || relativeDownloadPath.startsWith(`..${path.sep}`),
      ).toBe(true);
      expect((await fs.readFile(sharedFilePath)).equals(source)).toBe(true);
      expect((await fs.stat(sharedFilePath)).mode & 0o222).toBe(0);

      // Check the sender as well. Receiving the right file alone cannot show
      // whether the remote upload queue recorded a successful completion.
      await expect.poll(async () => {
        const response = await request.get(
          `${host.apiUrl}/api/v0/transfers/uploads?includeRemoved=true`,
          { headers: { Authorization: `Bearer ${hostToken}` } },
        );
        if (!response.ok()) return false;
        const uploads = (await response.json()) as Array<{
          username: string;
          directories: Array<{ files: Array<{ filename: string; state: string; bytesTransferred: number }> }>;
        }>;
        return uploads.some((user) => user.username === client.nodeCfg.username &&
          user.directories.some((directory) => directory.files.some((file) =>
            file.filename.includes(sharedFilename) &&
            file.state === 'Completed, Succeeded' &&
            Number(file.bytesTransferred) === source.length)));
      }, { timeout: 30_000 }).toBe(true);

      await page.getByTestId('nav-group-transfers').press('Enter');
      await page.getByTestId('nav-downloads').click();
      await expect(page.getByTestId('downloads-root')).toBeVisible();
      await expect(page.locator('.transfer-loaded-note')).toBeVisible();
      await page.setViewportSize({ width: 1366, height: 900 });
      await page.locator('.hide-completed-toggle label').click();
      await expect(page.locator('.hide-completed-toggle input')).not.toBeChecked();
      await expect(page.locator('.transfer-header-cell[data-colkey="size"]')).toBeVisible();
      await captureTask(page, 'downloads');
      await page.setViewportSize({ width: 320, height: 800 });
      await page.goto(client.nodeCfg.baseUrl + '/browse?user=' + encodeURIComponent(host.nodeCfg.username));
      await expect(page.getByTestId('browse-content')).toBeVisible();
      await expect(page.getByText('Journey', { exact: true }).first()).toBeVisible({ timeout: 30_000 });
      await captureTask(page, 'browse');
      await page.getByTestId('nav-settings').click();
      await page.getByText('Compact View', { exact: true }).click();
      await page.getByRole('button', { name: 'Save Local Preferences' }).click();
      await expect(page.getByTestId('nav-group-discover')).toBeVisible();
      expect((await fs.readFile(configPath)).equals(configBefore)).toBe(true);

      const renamedLifecycleFolderName = [
        'after-rescan',
        process.pid,
        Date.now(),
      ].join('-');
      const renamedLifecycleFolderPath = path.join(
        lifecycleFixtureDirectory,
        renamedLifecycleFolderName,
      );
      await fs.rename(lifecycleFolderPath, renamedLifecycleFolderPath);
      lifecycleFolderPath = renamedLifecycleFolderPath;
      lifecycleFilePath = path.join(lifecycleFolderPath, lifecycleFilename);
      await requestShareScan(request, host.apiUrl, { Authorization: `Bearer ${hostToken}` });
      await waitForShareScanIdle(request, host, hostToken);

      const refreshedBrowse = await request.get(
        `${client.apiUrl}/api/v0/users/${encodeURIComponent(host.nodeCfg.username)}/browse`,
        { headers: { Authorization: `Bearer ${clientToken}` } },
      );
      const refreshedBrowseBody = await refreshedBrowse.text();
      expect(refreshedBrowse.ok(), refreshedBrowseBody).toBe(true);
      const refreshedBrowsePayload = JSON.parse(refreshedBrowseBody) as {
        directories: Array<{
          name: string;
          files: Array<{ filename: string }>;
        }>;
      };
      const refreshedDirectoryNames = refreshedBrowsePayload.directories
        .map(({ name }) => name.split(/[\\/]/).pop());
      const refreshedFilenames = refreshedBrowsePayload.directories
        .flatMap(({ files }) => files.map(({ filename }) => filename));
      expect(refreshedDirectoryNames).toContain(renamedLifecycleFolderName);
      expect(refreshedFilenames).toContain(lifecycleFilename);
      expect(refreshedBrowseBody).toContain('Lifecycle');
      expect(refreshedDirectoryNames).not.toContain(lifecycleFolderName);
      expect(refreshedFilenames).not.toContain(excludedFilename);

      await page.goto(`${client.nodeCfg.baseUrl}/searches`, {
        waitUntil: 'domcontentloaded',
      });
      const lifecycleSearchInput = page.getByTestId('search-input');
      await expect(lifecycleSearchInput).toBeEnabled({ timeout: 30_000 });
      await lifecycleSearchInput.fill(lifecycleFilename);
      const lifecycleSearchCreated = page.waitForResponse((response) =>
        new URL(response.url()).pathname === '/api/v0/searches' &&
        response.request().method() === 'POST',
      );
      await lifecycleSearchInput.press('Enter');
      const lifecycleSearchResponse = await lifecycleSearchCreated;
      expect(lifecycleSearchResponse.ok(), await lifecycleSearchResponse.text()).toBe(true);
      await expect(page).toHaveURL(/\/searches\/[^/]+$/);

      await page.getByRole('textbox').fill('');
      const lifecyclePeerResult = page
        .locator('.result-card')
        .filter({ hasText: host.nodeCfg.username });
      await expect(lifecyclePeerResult).toBeVisible({ timeout: 60_000 });
      const lifecycleFileRow = lifecyclePeerResult
        .locator('.filelist-table tbody tr')
        .filter({ hasText: lifecycleFilename });
      await expect(lifecycleFileRow).toBeVisible();
      const lifecycleFileSelection = lifecycleFileRow.getByRole('checkbox', {
        name: lifecycleFilename,
      });
      await lifecycleFileSelection.focus();
      await page.keyboard.press('Space');
      await expect(lifecycleFileSelection).toBeChecked();
      await lifecyclePeerResult.getByRole('button', { name: 'Download', exact: true }).click();

      const lifecycleSource = await fs.readFile(lifecycleFilePath);
      let lifecycleLocalFilename = '';
      await expect.poll(async () => {
        const response = await request.get(
          `${client.apiUrl}/api/v0/transfers/downloads`,
          { headers: { Authorization: `Bearer ${clientToken}` } },
        );
        if (!response.ok()) return false;
        const transfers = (await response.json()) as Array<{
          directories?: Array<{
            files?: Array<{
              bytesTransferred?: number;
              filename?: string;
              localFilename?: string;
              state?: string;
            }>;
          }>;
          username?: string;
        }>;
        return transfers.some((user) =>
          user.username === host.nodeCfg.username &&
          user.directories?.some((directory) =>
            directory.files?.some((file) => {
              if (
                !file.filename?.includes(lifecycleFilename) ||
                file.state !== 'Completed, Succeeded' ||
                Number(file.bytesTransferred) < lifecycleSource.length ||
                !file.localFilename
              ) {
                return false;
              }

              lifecycleLocalFilename = file.localFilename;
              return true;
            }),
          ),
        );
      }, { intervals: [250, 500, 1_000], timeout: 90_000 }).toBe(true);

      expect((await fs.readFile(lifecycleLocalFilename)).equals(lifecycleSource)).toBe(true);
      await expect.poll(async () => {
        const response = await request.get(
          `${host.apiUrl}/api/v0/transfers/uploads?includeRemoved=true`,
          { headers: { Authorization: `Bearer ${hostToken}` } },
        );
        if (!response.ok()) return false;
        const uploads = (await response.json()) as Array<{
          username: string;
          directories: Array<{ files: Array<{ filename: string; state: string; bytesTransferred: number }> }>;
        }>;
        return uploads.some((user) => user.username === client.nodeCfg.username &&
          user.directories.some((directory) => directory.files.some((file) =>
            file.filename.includes(lifecycleFilename) &&
            file.state === 'Completed, Succeeded' &&
            Number(file.bytesTransferred) === lifecycleSource.length)));
      }, { timeout: 30_000 }).toBe(true);
    } finally {
      await context.close();
    }
  });

  test('changes DHT policy across restarts while ordinary transfers continue', async ({
    browser,
    request,
  }) => {
    test.setTimeout(360_000);
    const router = publicDhtRouter;
    if (!router) throw new Error('The controlled DHT router did not start.');

    // The preceding alias-rescan journey renames lifecycleFolderPath. Rebuild
    // these paths from its current value so the DHT transfer fixture follows it.
    lanTransferPath = path.join(lifecycleFolderPath, lanTransferFilename);
    disabledTransferPath = path.join(lifecycleFolderPath, disabledTransferFilename);

    await waitForHealth(request, host.nodeCfg.baseUrl);
    await waitForHealth(request, client.nodeCfg.baseUrl);
    let hostToken = await authenticate(request, host);
    const clientToken = await authenticate(request, client);
    await Promise.all([
      waitForSoulseekLogin(request, host, hostToken),
      waitForSoulseekLogin(request, client, clientToken),
    ]);
    await waitForDhtStatus(request, host, hostToken, { enabled: true, lanOnly: false });
    await expect.poll(() => router.packetCount, {
      intervals: [250, 500, 1_000],
      timeout: 30_000,
    }).toBeGreaterThan(0);

    const context = await browser.newContext({
      viewport: { height: 800, width: 320 },
    });
    const page = await context.newPage();
    try {
      await login(page, host.nodeCfg);
      hostToken = await setDhtPolicyAndRestart(page, request, host, true, true);
      const clientPage = await context.newPage();
      await login(clientPage, client.nodeCfg);
      const lanPacketCount = router.packetCount;
      await new Promise((resolve) => setTimeout(resolve, 2_000));
      expect(router.packetCount).toBe(lanPacketCount);
      await downloadSharedFileThroughUi(
        clientPage, request, host, client, hostToken, clientToken, lanTransferFilename, lanTransferPath,
      );

      hostToken = await setDhtPolicyAndRestart(page, request, host, false, true);
      const disabledPacketCount = router.packetCount;
      await new Promise((resolve) => setTimeout(resolve, 2_000));
      expect(router.packetCount).toBe(disabledPacketCount);
      await downloadSharedFileThroughUi(
        clientPage, request, host, client, hostToken, clientToken,
        disabledTransferFilename, disabledTransferPath,
      );

      hostToken = await setDhtPolicyAndRestart(page, request, host, true, false);
      await expect.poll(() => router.packetCount, {
        intervals: [250, 500, 1_000],
        timeout: 30_000,
      }).toBeGreaterThan(disabledPacketCount);
      await waitForDhtStatus(request, host, hostToken, { enabled: true, lanOnly: false });
    } finally {
      await context.close();
    }
  });

  test('sends and receives a Soulseek private message in the Messages UI', async ({
    browser,
    request,
  }) => {
    await waitForHealth(request, host.nodeCfg.baseUrl);
    await waitForHealth(request, client.nodeCfg.baseUrl);
    const [hostToken, clientToken] = await Promise.all([
      authenticate(request, host),
      authenticate(request, client),
    ]);
    await Promise.all([
      waitForSoulseekLogin(request, host, hostToken),
      waitForSoulseekLogin(request, client, clientToken),
    ]);

    const hostContext = await browser.newContext({
      viewport: { height: 800, width: 320 },
    });
    const clientContext = await browser.newContext({
      viewport: { height: 800, width: 320 },
    });
    const hostPage = await hostContext.newPage();
    const clientPage = await clientContext.newPage();
    try {
      await Promise.all([
        login(hostPage, host.nodeCfg),
        login(clientPage, client.nodeCfg),
      ]);
      await Promise.all([
        hostPage.goto(`${host.nodeCfg.baseUrl}/messages`, {
          waitUntil: 'domcontentloaded',
        }),
        clientPage.goto(`${client.nodeCfg.baseUrl}/messages`, {
          waitUntil: 'domcontentloaded',
        }),
      ]);

      await Promise.all([
        openDirectMessage(hostPage, client.nodeCfg.username),
        openDirectMessage(clientPage, host.nodeCfg.username),
      ]);
      expect(await hostPage.evaluate(
        () => document.documentElement.scrollWidth > window.innerWidth,
      )).toBe(false);
      expect(await clientPage.evaluate(
        () => document.documentElement.scrollWidth > window.innerWidth,
      )).toBe(false);

      const message = `local journey check ${Date.now()}`;
      await hostPage.getByRole('textbox', {
        name: `Message @${client.nodeCfg.username}`,
      }).fill(message);
      const sent = hostPage.waitForResponse((response) =>
        new URL(response.url()).pathname ===
          `/api/v0/conversations/${client.nodeCfg.username}` &&
        response.request().method() === 'POST',
      );
      await hostPage.getByRole('button', { name: 'Send' }).click();
      const sendResponse = await sent;
      expect(sendResponse.status(), await sendResponse.text()).toBe(201);

      await expect(hostPage.getByText(message, { exact: true }))
        .toBeVisible({ timeout: 15_000 });
      await expect(clientPage.getByText(message, { exact: true }))
        .toBeVisible({ timeout: 15_000 });
      await captureTask(clientPage, 'messages');
    } finally {
      await Promise.all([hostContext.close(), clientContext.close()]);
    }
  });

  test('recovers from a missing route chunk without clearing browser state', async ({ page }) => {
    const { baseUrl } = client.nodeCfg;
    await login(page, client.nodeCfg);
    await page.goto(baseUrl + '/dashboard', { waitUntil: 'domcontentloaded' });
    await expect(page.getByTestId('dashboard-root')).toBeVisible();
    await page.evaluate(() => sessionStorage.setItem('journey-marker', 'retained'));
    await page.getByTestId('nav-group-discover').click();
    const wishlist = page.getByTestId('nav-wishlist');
    await expect(wishlist).toBeVisible();
    const chunks = /\.js(?:\?.*)?$/;
    let blocked = 0;
    await page.route(chunks, async (route) => {
      if (new URL(route.request().url()).origin !== new URL(baseUrl).origin) {
        await route.continue();
        return;
      }
      blocked++;
      await route.fulfill({ status: 404, contentType: 'text/plain', body: 'Retired fixture chunk' });
    });
    try {
      await wishlist.click();
      await expect(page.getByTestId('route-recovery')).toBeVisible();
      await expect(page.getByTestId('nav-search')).toBeVisible();
      expect(blocked).toBeGreaterThan(0);
    } finally {
      await page.unroute(chunks);
    }
    await page.getByTestId('route-recovery').getByRole('button', { name: 'Refresh' }).click();
    await expect(page).toHaveURL(/\/wishlist$/);
    await expect(page.locator('.wishlist-container')).toBeVisible({ timeout: 30_000 });
    expect(await page.evaluate(() => sessionStorage.getItem('journey-marker'))).toBe('retained');
  });

  test('revokes a remembered login across tabs and preserves a tab-only callback', async ({
    page, request,
  }) => {
    const { baseUrl } = client.nodeCfg;
    await login(page, client.nodeCfg);
    const shared = await page.context().newPage();
    const independent = await page.context().newPage();
    const token = await authenticate(request, client);
    const info = baseUrl + '/system/info';
    // Exercise the post-provider handoff with a daemon-issued JWT. Keep
    // credentials out of Playwright navigation logs and server requests.
    await independent.addInitScript((jwt) => {
      if (location.pathname === '/system/info' && !sessionStorage.getItem('slskd-token')) {
        history.replaceState(null, '', '#oidc_token=' + encodeURIComponent(jwt));
      }
    }, token);
    await Promise.all([shared.goto(info), independent.goto(info)]);
    for (const tab of [shared, independent]) {
      await expect(tab.getByTestId('system-overview')).toBeVisible();
    }
    expect(await independent.evaluate(() => location.hash === '' &&
      !!sessionStorage.getItem('slskd-token'))).toBe(true);
    const remembered = await page.evaluate(() => localStorage.getItem('slskd-token'));
    expect(Boolean(remembered)).toBe(true);
    await page.getByTestId('logout').click();
    const revoked = page.waitForResponse((response) =>
      new URL(response.url()).pathname === '/api/v0/session' &&
      response.request().method() === 'DELETE',
    );
    await page.locator('.ui.modal button.negative').click();
    expect((await revoked).status()).toBe(204);
    for (const tab of [page, shared]) {
      await expect(tab.getByTestId('login-username')).toBeVisible();
    }
    const check = (jwt: string | null) => request.get(baseUrl + '/api/v0/session', {
      headers: { Authorization: 'Bearer ' + jwt },
    });
    expect((await check(remembered)).status()).toBe(401);
    expect((await check(token)).status()).toBe(200);
    await expect(independent.getByTestId('system-overview')).toBeVisible();
  });

  async function verifyReconnect(page: Page, request: APIRequestContext, baseUrl: string) {
    const started = Date.now();
    const record = (state: string) => console.log(JSON.stringify({
      state, elapsedMs: Date.now() - started, proxied: baseUrl !== client.apiUrl,
    }));
    const token = await authenticate(request, client);
    const headers = { Authorization: `Bearer ${token}` };
    const endpoint = `${client.apiUrl}/api/v0/server`;
    await waitForSoulseekLogin(request, client, token);
    await login(page, { ...client.nodeCfg, baseUrl });
    await page.goto(`${baseUrl}/system/info`, { waitUntil: 'domcontentloaded' });
    const overview = page.getByTestId('system-overview');
    await expect(overview).toBeVisible();

    const searchPage = await page.context().newPage();
    try {
      await searchPage.goto(baseUrl + '/searches', { waitUntil: 'domcontentloaded' });
      const searchInput = searchPage.getByTestId('search-input');
      await expect(searchInput).toBeEnabled();
      for (let attempt = 0; attempt < 2; attempt += 1) {
        const disconnected = await request.delete(endpoint, {
          headers: { ...headers, 'Content-Type': 'application/json' },
          data: JSON.stringify(`Local reconnect test ${attempt + 1}`),
        });
        expect(disconnected.status()).toBe(204);
        await expect.poll(async () => {
          const response = await request.get(endpoint, { headers });
          return response.ok() && (await response.json()).isLoggedIn === false;
        }).toBe(true);
        await expect.poll(() => overview.innerText()).toMatch(
          /Disconnected|Connecting|Connected, not logged in|Retrying\.\.\./,
        );

        await expect(searchInput).toBeDisabled();
        await expect(searchPage.locator('[data-connection-phase]')).not.toHaveAttribute('data-connection-phase', 'authenticated');
        record('disconnected');
        expect((await request.put(endpoint, { headers })).ok()).toBe(true);
        await waitForSoulseekLogin(request, client, token);
        await expect(overview).toContainText(client.nodeCfg.username);
        await expect(overview.getByText('Connected', { exact: true })).toBeVisible();
        await expect(searchPage.locator('[data-connection-phase]')).toHaveAttribute('data-connection-phase', 'authenticated');
        await expect(searchInput).toBeEnabled();
        record('logged-in');
      }
    } finally {
      await searchPage.close();
    }

    const transfer = async (filename: string, duringDownload?: (bytes: number) => Promise<void>) => {
      const other = await page.context().newPage();
      try {
        await downloadSharedFileThroughUi(
          other, request, host, client, await authenticate(request, host), token,
          filename, path.join(lifecycleFolderPath, filename), baseUrl, duringDownload,
        );
        record('transferred-' + filename);
      } finally {
        await other.close();
      }
    };

    const proxied = baseUrl !== client.apiUrl;
    if (proxied) {
      const server = soulseekProxy;
      if (!server) throw new Error('Missing Soulfind fixture proxy');
      const hostToken = await authenticate(request, host);
      const idle = await page.context().newPage();
      try {
        await idle.goto(baseUrl + '/system/info', { waitUntil: 'domcontentloaded' });
        const idleOverview = idle.getByTestId('system-overview');
        await expect(idleOverview.getByText('Connected', { exact: true })).toBeVisible();
        await transfer(reconnectFiles[0], async (bytes) => {
          record('download-in-progress-' + bytes);
          await page.bringToFront();
          const session = await page.context().newCDPSession(idle);
          await session.send('Page.setWebLifecycleState', { state: 'frozen' });
          try {
            // Drop both peers' actual server sockets. Do not request a manual reconnect.
            server.setOffline(true);
            record('server-unavailable');
            await expect.poll(async () => {
              const response = await request.get(endpoint, { headers });
              return response.ok() && (await response.json()).isLoggedIn === false;
            }, { timeout: 30_000 }).toBe(true);
            await expect.poll(() => overview.innerText(), { timeout: 30_000 }).toMatch(
              /Disconnected|Connecting|Connected, not logged in|Retrying\.\.\./,
            );
            record('outage-visible');
            await session.send('Page.setWebLifecycleState', { state: 'active' });
            await idle.bringToFront();
            await expect.poll(() => idleOverview.innerText(), { timeout: 30_000 }).toMatch(
              /Disconnected|Connecting|Connected, not logged in|Retrying\.\.\./,
            );
            record('resumed-tab-observed-outage');
          } finally {
            server.setOffline(false);
          }
          await Promise.all([
            waitForSoulseekLogin(request, host, hostToken),
            waitForSoulseekLogin(request, client, token),
          ]);
          await expect(idleOverview.getByText('Connected', { exact: true })).toBeVisible();
          await expect(idleOverview).toContainText(client.nodeCfg.username);
          await expect(overview.getByText('Connected', { exact: true })).toBeVisible();
          record('automatic-reconnect');
        });
      } finally {
        await idle.close();
      }
    }

    await page.reload({ waitUntil: 'domcontentloaded' });
    await expect(overview).toBeVisible();
    await expect(overview).toContainText(client.nodeCfg.username);
    await expect(overview.getByText('Connected', { exact: true })).toBeVisible();
    record('reloaded');
    if (proxied) await transfer(reconnectFiles[1]);
  }

  test('keeps System Info current through repeated local server reconnects', async ({
    page, request,
  }) => {
    await verifyReconnect(page, request, client.apiUrl);
  });

  test('recovers live System Info behind a delayed HTTP and WebSocket reverse proxy', async ({
    page, request,
  }) => {
    test.setTimeout(420_000);
    const { preview } = await import('vite');
    const delay = new LatencyTcpProxy(Number(new URL(client.apiUrl).port), 15, 5);
    const target = 'http://127.0.0.1:' + await delay.start();
    try {
      const proxy = await preview({
        configFile: false,
        build: { outDir: 'build' },
        preview: {
          host: '127.0.0.1',
          port: 0,
          proxy: { '/': { target, ws: true } },
        },
      });
      try {
        const address = proxy.httpServer.address();
        if (!address || typeof address === 'string') throw new Error('Missing proxy port');
        await verifyReconnect(page, request, 'http://127.0.0.1:' + address.port);
        expect(delay.traffic.hostToListener).toBeGreaterThan(0);
      } finally {
        await page.close();
        await proxy.close();
      }
    } finally {
      await delay.close();
    }
  });
});
