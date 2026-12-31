import 'semantic-ui-less/semantic.less';
import '../../src/components/App.css';
import '../../src/components/Transfers/Transfers.css';
import React from 'react';
import { createRoot } from 'react-dom/client';
import { MemoryRouter } from 'react-router-dom';
import { Menu, Sidebar } from 'semantic-ui-react';
import ConnectionStatusMenuItem from '../../src/components/ConnectionStatusMenuItem';
import Dashboard from '../../src/components/Dashboard/Dashboard';
import PrimaryNavigation from '../../src/components/PrimaryNavigation';
import TransferTable from '../../src/components/Transfers/TransferTable';
import { setInterfaceLanguage } from '../../src/lib/interfaceLocale';
import Footer from '../../src/components/Shared/Footer';
import { setExperiencePreferencesSnapshot } from '../../src/lib/experiencePreferences';
import { transferKey } from '../../src/lib/transferStore';
import api from '../../src/lib/api';

const params = new URLSearchParams(location.search);
const locale = params.get('locale') || 'en';
const size = Number(params.get('size') || 0);
const root = createRoot(document.getElementById('root'));
const frame = () => new Promise((resolve) => requestAnimationFrame(resolve));
const paint = async () => { await frame(); await frame(); };
const noop = () => {};

function table(count, active) {
  const transfers = Array.from({ length: count }, (_, i) => ({
    direction: 'Download', filename: `Track ${i}.flac`, id: String(i),
    requestedAt: new Date(Date.UTC(2026, 0, 1, 0, 0, i)).toISOString(),
    size: i + 1, state: 'Queued', username: `peer-${i % 12}`,
  }));
  if (active) transfers[0] = active;
  const selected = transfers.slice(0, Math.min(2, count));
  return <TransferTable direction="download" transfers={transfers} selectedFiles={selected}
    selectedKeys={new Set(selected.map(transferKey))} onSelectAll={noop} onSelectionChange={noop}
    onOpenRequest={noop} onCancel={noop} onCancelSelected={noop} onRetry={noop}
    onRetrySelected={noop} onRemove={noop} onRemoveSelected={noop} />;
}

function Recovery() {
  const [server, setServer] = React.useState({ isConnected: false });
  React.useEffect(() => {
    api.put = async (url) => {
      if (url !== '/server') throw new Error('Unexpected request');
      setServer({ snapshotStale: true });
      setTimeout(() => setServer({ isConnected: true }), 1200);
    };
    api.delete = async () => setServer({ isConnected: false });
  }, []);
  return <Menu><ConnectionStatusMenuItem mode="Server" server={server} /></Menu>;
}

// The browser never receives daemon addresses, credentials or file paths.
async function followLoad() {
  const results = [];
  const deadline = performance.now() + 300000;
  while (results.filter((result) => result.times.length === 20).length < 6 && performance.now() < deadline) {
    await new Promise((resolve) => setTimeout(resolve, 100));
    const response = await fetch('/progress.json', { cache: 'no-store' });
    if (response.status === 404) continue;
    if (!response.ok) throw new Error('Could not read transfer progress');
    const data = await response.json();
    const { backgroundFiles, optional, bytesTransferred, size } = data;
    if (!(bytesTransferred > 0 && bytesTransferred < size)) continue;
    let current = results.find((r) => r.backgroundFiles === backgroundFiles && r.optional === optional);
    if (current?.times.length === 20) continue;
    const start = performance.now();
    const file = { ...data, direction: 'Download', filename: 'track.wav', id: '1',
      state: 'InProgress', username: 'fixture' };
    root.render(<MemoryRouter key={String(optional) + backgroundFiles}>{table(1, file)}</MemoryRouter>);
    await paint();
    const grid = document.querySelector('[role=grid]');
    if (!grid?.textContent.includes('track.wav')) throw new Error('Missing active transfer');
    if (!current) {
      current = { backgroundFiles, optional, renderMs: Math.round(performance.now() - start),
        firstByte: bytesTransferred, times: [] };
      results.push(current);
    }
    current.lastByte = bytesTransferred;
    const column = grid.querySelector('[data-colkey=requested]');
    for (let i = 0; i < 2; i++) current.times.push(await sort(column));
    if (current.times.length === 20) {
      current.sortP95Ms = current.times.sort((a, b) => a - b)[18];
      current.failed = current.lastByte <= current.firstByte || current.renderMs > 2000 ||
        current.sortP95Ms > 250 || document.documentElement.scrollWidth > innerWidth;
    }
    document.title = JSON.stringify(results);
  }
  if (results.length !== 6 || results.some((r) => r.failed !== false)) {
    throw new Error('Incomplete or over-budget workload ' + JSON.stringify(results));
  }
}

async function sort(column) {
  const previous = column.getAttribute('aria-sort');
  const before = performance.now();
  column.querySelector('button').click();
  await paint();
  if (previous === column.getAttribute('aria-sort')) throw new Error('Sort did not change');
  return Math.round(performance.now() - before);
}

async function run() {
  await setInterfaceLanguage(locale);
  setExperiencePreferencesSnapshot({ compactNavigation: params.has('compact') });
  localStorage.removeItem('slskdn:setup-prompt-dismissed:v1');
  localStorage.removeItem('slskdn-transfer-columns-download');
  api.get = async (url) => {
    if (['/network/stats', '/transfers/speeds', '/application/build?checkForUpdates=true'].includes(url)) {
      return { data: {} };
    }
    if (url !== '/telemetry/reports/transfers/summary') throw new Error('Unexpected fixture request');
    return { data: {
      download: { succeeded: { count: 1, totalBytes: 1048576 } },
      upload: { succeeded: { count: 24, totalBytes: 3145728 } },
    } };
  };
  if (params.has('live')) return followLoad();
  if (params.has('width')) {
    const width = Number(params.get('width'));
    if (![320, 390, 768, 1024].includes(width)) throw new Error('Unsupported viewport');
    params.delete('width');
    root.render(<iframe title="Synthetic viewport" style={{ width, height: '100vh', border: 0 }}
      src={`?${params}`} />);
    return;
  }
  const grid = params.has('size');
  if (![0, 1, 100, 10000].includes(size)) throw new Error('Unsupported workload');
  const view = params.has('recovery') ? <Recovery /> : params.has('footer') ? <Footer /> : grid ? table(size) : <>
    <Sidebar animation="overlay" as={Menu} className="navigation" direction="top"
      horizontal="true" icon="labeled" inverted visible width="thin">
      <PrimaryNavigation isAgent={false} navActivity={{}} version={{ isCanary: false }} />
    </Sidebar>
    <Dashboard options={{}} state={{server: {isConnected: false}}} />
  </>;
  const start = performance.now();
  root.render(<MemoryRouter>{view}</MemoryRouter>);
  await paint();
  const elapsed = Math.round(performance.now() - start);
  await document.fonts.ready;
  await paint();
  const report = { locale, width: innerWidth, overflow: document.documentElement.scrollWidth - innerWidth };
  if (grid) {
    const rows = document.querySelector('[role=grid]');
    if (rows?.getAttribute('aria-rowcount') !== String(size)) throw new Error('Missing transfers');
    report.size = size;
    report.renderMs = elapsed;
    report.mounted = rows.querySelectorAll('[role=row]').length - 1;
    if (params.has('measure')) {
      const column = rows.querySelector('[aria-sort=descending]');
      const times = [];
      for (let i = 0; i < 20; i++) {
        times.push(await sort(column));
      }
      report.sortP95Ms = times.sort((a, b) => a - b)[18];
    }
  }
  if (params.has('measure') && (report.overflow > 0 || report.renderMs > 2000 ||
    report.mounted > 100 || (size && !report.mounted) || report.sortP95Ms > 250)) {
    report.failed = true;
  }
  if (params.has('footer')) report.links = Array.from(document.links, (link) => link.href);
  const publish = () => {
    const active = document.activeElement;
    report.focus = active.dataset.testid || active.textContent?.trim().slice(0, 35);
    if (active === document.body) delete report.focus;
    report.sort = document.querySelector('[aria-sort=ascending],[aria-sort=descending]')?.getAttribute('aria-sort');
    report.phase = active.dataset.connectionPhase;
    report.disabled = active.getAttribute('aria-disabled') || undefined;
    report.widthPx = active.getAttribute('aria-valuenow') || undefined;
    document.title = JSON.stringify(report);
    if (window.parent !== window) window.parent.document.title = document.title;
  };
  for (const event of ['focusin', 'keydown', 'click']) {
    document.addEventListener(event, () => requestAnimationFrame(publish));
  }
  if (params.has('recovery')) {
    new MutationObserver(publish).observe(document.getElementById('root'), { attributes: true, subtree: true });
  }
  publish();
}
run().catch((error) => { document.title = error.message; });
