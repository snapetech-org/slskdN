import { readFileSync } from 'node:fs';
import { expect, test, type Locator, type Page, type WebSocketRoute } from '@playwright/test';
import { MultiPeerHarness } from './harness/MultiPeerHarness';

test.skip(process.env.RUN_ACCESSIBLE_JOURNEYS !== '1', 'Requires isolated loopback Soulfind');
test.use({
  forcedColors: 'active',
  serviceWorkers: 'block',
  viewport: { width: 640, height: 470 },
  deviceScaleFactor: 2,
});
const harness = new MultiPeerHarness();
test.beforeAll(async () => {
  await harness.startNode('A', [], {
    noConnect: false,
    dhtEnabled: false,
    scenePodBridge: false,
    soulseekServerAddress: '127.0.0.1',
    soulseekServerPort: 2242,
  });
});
test.afterAll(async () => {
  await harness.stopAll();
});

async function focus(page: Page, target: Locator) {
  await expect(target).toBeVisible({ timeout: 8000 });
  await target.focus();
  await expect(target).toBeFocused({ timeout: 1500 });
  // Let the AT-SPI focus event reach Orca before the next keyboard action.
  await page.waitForTimeout(450);
}

for (const locale of ['en', 'ar']) {
  test('keyboard journey ' + locale, async ({ page }) => {
    const log = process.env.SLSKDN_ORCA_LOG;
    const offset = log ? readFileSync(log).length : 0;
    const labels: string[] = [];
    const remember = async (target: Locator) => {
      const label = await target.getAttribute('aria-label');
      expect(label).toBeTruthy();
      labels.push(label!);
    };
    const node = harness.getNode('A').nodeCfg;
    await page.addInitScript(
      (lang) => localStorage.setItem('slskdn.interface-language', lang),
      locale,
    );
    await page.goto(node.baseUrl);
    expect(await page.evaluate(() => matchMedia('(forced-colors: active)').matches)).toBe(true);
    const user = page.getByTestId('login-username').locator('input');
    const password = page.getByTestId('login-password').locator('input');
    await focus(page, user);
    await remember(user);
    await page.keyboard.type(node.username);
    await page.keyboard.press('Tab');
    await expect(password).toBeFocused();
    await remember(password);
    await page.waitForTimeout(600);
    await page.keyboard.type(node.password);
    await page.keyboard.press('Enter');
    await expect(user).toBeHidden({ timeout: 5000 });
    let socket: WebSocketRoute | undefined;
    let resume!: () => void;
    const reconnect = new Promise<void>((resolve) => {
      resume = resolve;
    });
    await page.routeWebSocket('**/hub/application*', async (route) => {
      if (socket) await reconnect;
      socket = route;
      route.connectToServer();
    });
    await page.goto(node.baseUrl + '/searches');
    const field = page.getByTestId('search-input');
    await expect(field).toBeEnabled({ timeout: 8000 });
    const disclosure = page.locator('button[aria-expanded]:has(i.angle.down)').first();
    await focus(page, disclosure);
    await remember(disclosure);
    await page.keyboard.press('Space');
    const expanded = page.locator('button[aria-expanded=true]:focus');
    await expect(expanded).toBeFocused({ timeout: 1500 });
    await page.waitForTimeout(500);
    await page.keyboard.press('Enter');
    await expect(disclosure).toBeFocused();
    await focus(page, field);
    await remember(field);
    await expect(field).toHaveAttribute('dir', locale === 'ar' ? 'rtl' : 'ltr');
    expect(socket).toBeDefined();
    const query = 'Accessible' + locale;
    await page.keyboard.type(query);
    const first = socket;
    await first!.close({ code: 1011, reason: 'Fixture interruption' });
    try {
      await expect(field).toHaveJSProperty('readOnly', true, { timeout: 4000 });
      await expect(field).toBeFocused();
      await page.keyboard.press('Enter');
      await page.waitForTimeout(450);
      expect(new URL(page.url()).pathname).toBe('/searches');
    } finally {
      resume();
    }
    await expect.poll(() => socket !== first, { timeout: 12000 }).toBeTruthy();
    await expect(field).toBeEnabled();
    await expect(field).toBeFocused({ timeout: 2000 });
    await expect(field).toBeEditable();
    await expect(field).toHaveValue(query);
    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/\/searches\/[^/]+$/, { timeout: 5000 });
    const stop = page.locator('button.negative[aria-label*="' + query + '"]').first();
    await focus(page, stop);
    await remember(stop);
    const cancelled = page.waitForResponse(
      (r) => r.request().method() === 'PUT' && r.url().includes('/api/v0/searches/'),
      { timeout: 5000 },
    );
    await page.keyboard.press('Enter');
    expect((await cancelled).ok()).toBe(true);
    await page.goto(node.baseUrl + '/system/info');
    const opener = page.locator('button:has(i.clipboard.list)');
    await focus(page, opener);
    await remember(opener);
    await page.keyboard.press('Enter');
    const dialog = page.getByRole('dialog');
    const preview = dialog.locator('textarea');
    await expect(preview).toBeFocused({ timeout: 3000 });
    await remember(preview);
    await page.waitForTimeout(750);
    await page.keyboard.press('Shift+Tab');
    await expect(dialog.getByRole('button').last()).toBeFocused({ timeout: 2000 });
    await page.waitForTimeout(450);
    await page.keyboard.press('Tab');
    await expect(preview).toBeFocused({ timeout: 2000 });
    await page.keyboard.press('Escape');
    await expect(opener).toBeFocused({ timeout: 2000 });
    await page.goto(node.baseUrl + '/system/policies');
    await expect(page.locator('#dht')).toBeAttached();
    const switches = page.locator(
      '.admin-policies #dht + .fields input[type=checkbox][aria-label*="DHT"]',
    );
    await expect(switches).toHaveCount(2, { timeout: 3000 });
    for (const control of await switches.all()) {
      const was = await control.isChecked();
      await focus(page, control);
      await remember(control);
      await page.keyboard.press('Space');
      await expect(control).toBeChecked({ checked: !was, timeout: 1500 });
      await page.waitForTimeout(650);
      await page.keyboard.press('Space');
      await expect(control).toBeChecked({ checked: was, timeout: 1500 });
    }
    if (log) {
      const speech = readFileSync(log)
        .subarray(offset)
        .toString()
        .split('\n')
        .filter((line) => line.includes('SPEECH OUTPUT:'))
        .join('\n');
      for (const label of [...labels, 'expanded', 'collapsed', 'check box', 'not checked']) {
        expect(speech.includes(label), 'Missing Orca output for ' + label).toBe(true);
      }
      console.log(locale, 'Orca confirmed', labels);
    }
  });
}
