import { swarmActivity } from './swarmActivity';

const clamp = (value) => Math.max(0, Math.min(100, value));

const countSecurityWarnings = (mesh = {}) =>
  (mesh.warnings?.length || 0) +
  (mesh.signatureVerificationFailures || 0) +
  (mesh.reputationBasedRejections || 0) +
  (mesh.rateLimitViolations || 0) +
  (mesh.quarantinedPeers || 0);

export const buildNetworkHealthScore = ({
  discoveredPeers = [],
  stats = {},
} = {}) => {
  const dht = stats.dht || {};
  const mesh = stats.mesh || {};
  const backfill = stats.backfill || {};
  const hashDb = stats.hashDb || {};
  const dhtNodes = dht.dhtNodeCount || 0;
  const discoveredCount = Math.max(
    discoveredPeers.length,
    dht.discoveredPeerCount || dht.totalPeersDiscovered || 0,
  );
  // Peer history survives disconnects. Only live registry counts indicate connectivity.
  const meshCount = dht.activeMeshConnections ?? mesh.connectedPeerCount ?? 0;
  const dhtRunning = dht.isDhtRunning === true;
  const dhtEnabled = dht.isEnabled === true;
  const lanOnly = dht.isLanOnly === true || dht.lanOnly === true;
  const securityWarningCount = countSecurityWarnings(mesh);
  const activeSwarms = swarmActivity(stats.swarmJobs).count;
  const hashEntries = hashDb.totalEntries || 0;
  const findings = [];
  let score = 100;

  if (!dhtEnabled) {
    score -= 10;
    findings.push({
      action: 'Enable DHT rendezvous only if you want mesh peer discovery.',
      area: 'DHT',
      severity: 'info',
      summary: 'DHT rendezvous disabled',
    });
  } else if (!dhtRunning && !lanOnly) {
    score -= 18;
    findings.push({
      action: 'Check DHT startup logs and listener configuration.',
      area: 'DHT',
      severity: 'warn',
      summary: 'DHT rendezvous not running',
    });
  } else if (!lanOnly && dhtNodes === 0 && discoveredCount === 0 && meshCount === 0) {
    score -= 30;
    findings.push({
      action: 'Verify firewall, NAT, container port publishing, and the Soulseek listen port.',
      area: 'Connectivity',
      severity: 'fail',
      summary: 'Public rendezvous has no visible peers',
    });
  } else if (lanOnly && discoveredCount === 0 && meshCount === 0) {
    score -= 8;
    findings.push({
      action: 'Add trusted local peers or disable LAN-only mode for public discovery.',
      area: 'Connectivity',
      severity: 'info',
      summary: 'LAN-only mode has no local peers yet',
    });
  }

  if (meshCount === 0) {
    score -= 12;
    findings.push({
      action: 'Search, download, or configure trusted peers so slskdN can discover mesh-capable nodes.',
      area: 'Mesh',
      severity: 'warn',
      summary: 'No connected mesh peers',
    });
  }

  if (securityWarningCount > 0) {
    score -= Math.min(25, securityWarningCount * 3);
    findings.push({
      action: 'Review Mesh Sync Security counters before trusting inbound evidence.',
      area: 'Security',
      severity: 'warn',
      summary: `${securityWarningCount} mesh security signal${securityWarningCount === 1 ? '' : 's'} visible`,
    });
  }

  if (hashEntries === 0) {
    score -= 6;
    findings.push({
      action: 'Let searches/downloads populate HashDb or run a conservative history backfill.',
      area: 'HashDb',
      severity: 'info',
      summary: 'No hash entries visible',
    });
  }

  if (backfill.pendingCount > 100 && !backfill.isActive) {
    score -= 6;
    findings.push({
      action: 'Run backfill in batches when the network is idle.',
      area: 'Backfill',
      severity: 'info',
      summary: `${backfill.pendingCount} pending backfill candidates`,
    });
  }

  return {
    findings,
    inputs: {
      activeSwarms,
      dhtEnabled,
      dhtNodes,
      dhtRunning,
      discoveredCount,
      hashEntries,
      lanOnly,
      meshCount,
      securityWarningCount,
    },
    label:
      score >= 85
        ? 'Healthy'
        : score >= 65
          ? 'Degraded'
          : 'Needs attention',
    score: clamp(score),
  };
};

export const formatNetworkHealthReport = (health) => {
  const lines = [
    'slskdN network health report',
    `Score: ${health.score}/100`,
    `Status: ${health.label}`,
    `Mesh peers: ${health.inputs.meshCount}`,
    `Discovered peers: ${health.inputs.discoveredCount}`,
    `DHT nodes: ${health.inputs.dhtNodes}`,
    `Hash entries: ${health.inputs.hashEntries}`,
    `Security signals: ${health.inputs.securityWarningCount}`,
    '',
  ];

  if (health.findings.length > 0) {
    lines.push('Findings:');
    health.findings.forEach((finding) => {
      lines.push(`- [${finding.severity.toUpperCase()}] ${finding.area}: ${finding.summary}`);
      lines.push(`  Action: ${finding.action}`);
    });
  } else {
    lines.push('Findings: none');
  }

  return lines.join('\n');
};
