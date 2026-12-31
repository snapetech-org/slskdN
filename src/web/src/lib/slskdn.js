import api from './api';

// Helper to safely call API endpoints that may not exist yet
const safeGet = async (endpoint, fallback = null) => {
  try {
    const response = await api.get(endpoint);
    return response.data;
  } catch (error) {
    // Return fallback for 404s or other errors - endpoint may not be implemented
    if (error?.response?.status === 404) {
      console.debug(
        `Endpoint ${endpoint} not found (expected during development)`,
      );
    }

    return fallback;
  }
};

// Capabilities API
export const getCapabilities = async () => {
  try {
    const { data } = await api.get('/slskdn/capabilities');
    if (!isRecord(data)) return null;
    if (data.featureGates === undefined) return Array.isArray(data.features) ? data : null;
    if (!isRecord(data.featureGates)) return null;
    return Object.values(data.featureGates).every((gate) => typeof gate?.enabled === 'boolean')
      ? data
      : null;
  } catch (error) {
    // Older servers did not expose the endpoint. A failed lookup on a modern
    // daemon must not turn every experimental control back on.
    return error?.response?.status === 404 ? { features: [], featureGates: {} } : null;
  }
};

export const getDiscoveredPeers = async () => {
  return safeGet('/capabilities/peers', { peers: [] });
};

// HashDatabase API
export const getHashDatabaseStats = async () => {
  return safeGet('/hashdb/stats', { currentSeqId: 0, totalHashEntries: 0 });
};

export const getHashDatabaseEntries = async (limit = 100, offset = 0) => {
  return safeGet(`/hashdb/entries?limit=${limit}&offset=${offset}`, {
    entries: [],
  });
};

export const getMetadataProcessingStatus = async (limit = 50) => {
  return safeGet(`/hashdb/metadata-processing?limit=${limit}`, {
    active: [],
    history: [],
  });
};

// Mesh API
export const getMeshStats = async () => {
  return safeGet('/mesh/stats', {
    currentSeqId: 0,
    isSyncing: false,
    knownMeshPeers: 0,
  });
};

export const getMeshPeers = async () => {
  return safeGet('/mesh/peers', { count: 0, peers: [] });
};

export const triggerMeshSync = async (username) => {
  try {
    return (await api.post(`/mesh/sync/${encodeURIComponent(username)}`)).data;
  } catch (error) {
    const message =
      error?.response?.data?.error ??
      error?.response?.data?.detail ??
      error?.message;

    return {
      error: typeof message === 'string' ? message : 'Sync failed',
      success: false,
    };
  }
};

// Backfill API
export const getBackfillStats = async () => {
  return safeGet('/backfill/stats', { isActive: false, isRunning: false });
};

export const getBackfillCandidates = async (limit = 50) => {
  return safeGet(`/backfill/candidates?limit=${limit}`, { candidates: [] });
};

export const backfillFromSearchHistory = async (options = {}) => {
  try {
    const searchParameters = new URLSearchParams();

    if (options.batchSize) {
      searchParameters.append('batchSize', options.batchSize);
    }

    if (options.reset) {
      searchParameters.append('reset', 'true');
    }

    const query = searchParameters.toString()
      ? `?${searchParameters.toString()}`
      : '';

    return (await api.post(`/hashdb/backfill/from-history${query}`)).data;
  } catch (error) {
    return { error: error?.message || 'Backfill failed', success: false };
  }
};

// MultiSource API
export const getActiveSwarmJobs = async () => {
  return safeGet('/multisource/jobs', []);
};

export const getSwarmJob = async (jobId) => {
  return safeGet(`/multisource/jobs/${encodeURIComponent(jobId)}`, null);
};

// DHT API
export const getDhtStatus = async () => {
  const dht = await safeGet('/dht/status', {
    dhtNodeCount: 0,
    isLanOnly: false,
    isBeaconCapable: false,
    isDhtRunning: false,
    verifiedBeaconCount: 0,
  });

  return {
    ...dht,
    isLanOnly: dht.isLanOnly ?? dht.lanOnly ?? false,
  };
};

const asArray = (value) => (Array.isArray(value) ? value : []);

const parseCapabilities = ({ capabilitiesJson, capabilitiesVersion }) => {
  let document = {};
  if (typeof capabilitiesJson === 'string') {
    try {
      document = JSON.parse(capabilitiesJson);
    } catch {
      document = {};
    }
  }

  return {
    features: asArray(document.features),
    version: document.version || capabilitiesVersion || 'slskdN',
  };
};

const normalizeSwarmJob = (job = {}) => {
  const completedChunks = Number(job.completedChunks) || 0;
  const totalChunks = Number(job.totalChunks) || 0;

  return {
    ...job,
    activeSources: job.activeSources ?? job.activeWorkers,
    downloadedBytes: job.downloadedBytes ?? job.bytesDownloaded ?? 0,
    jobId: job.jobId ?? job.id,
    progressPercent:
      job.progressPercent ??
      (totalChunks > 0 ? (completedChunks * 100) / totalChunks : 0),
    totalBytes: job.totalBytes ?? job.fileSize ?? 0,
    workers: asArray(job.workers),
  };
};

// Preserve missing observations. Neither a failed request nor a partial
// response proves the service is off.
const isRecord = (value) => value !== null && typeof value === 'object' && !Array.isArray(value);

const normalizeSwarmJobs = (jobs) =>
  Array.isArray(jobs) && jobs.every(isRecord) ? jobs.map(normalizeSwarmJob) : undefined;

// eslint-disable-next-line complexity
const normalizeNetworkStats = (snapshot) => {
  if (!isRecord(snapshot)) return null;
  const hasStats = ['dht', 'mesh', 'transport', 'hashDb', 'backfill', 'activity']
    .some((key) => isRecord(snapshot[key]));
  if (!hasStats && !Array.isArray(snapshot.swarmJobs)) {
    return null;
  }

  const rawBackfill = snapshot.backfill || {};
  const rawDht = snapshot.dht || {};
  const rawHashDatabase = snapshot.hashDb || {};
  const rawMesh = snapshot.mesh || {};
  const rawTransport = snapshot.transport || {};
  const totalFlacEntries = Number(rawHashDatabase.totalFlacEntries) || 0;
  const hashedFlacEntries = Number(rawHashDatabase.hashedFlacEntries) || 0;

  return {
    backfill: {
      ...rawBackfill,
      isActive:
        rawBackfill.isActive ??
        rawBackfill.isRunning ??
        (Number(rawBackfill.active) || 0) > 0,
    },
    capabilities: parseCapabilities(snapshot),
    dht: {
      ...rawDht,
      isLanOnly: rawDht.isLanOnly ?? rawDht.lanOnly ?? false,
    },
    discoveredPeers: asArray(snapshot.discoveredPeers).map((peer) => ({
      ...peer,
      lastSeenAt: peer.lastSeenAt ?? peer.lastSeen,
      version: peer.version ?? peer.clientVersion,
    })),
    hashDb: {
      ...rawHashDatabase,
      coveragePercent:
        rawHashDatabase.coveragePercent ??
        (totalFlacEntries > 0
          ? (hashedFlacEntries * 100) / totalFlacEntries
          : undefined),
      currentSeqId: rawHashDatabase.currentSeqId ?? 0,
      dbSizeBytes:
        rawHashDatabase.dbSizeBytes ??
        rawHashDatabase.databaseSizeBytes ??
        0,
      totalEntries:
        rawHashDatabase.totalHashEntries ??
        rawHashDatabase.totalEntries ??
        0,
    },
    mesh: {
      ...rawMesh,
      connectedPeerCount:
        rawDht.activeMeshConnections ?? rawMesh.connectedPeerCount ?? 0,
      isSyncing: rawMesh.isSyncing ?? false,
      localSeqId: rawMesh.currentSeqId ?? rawMesh.localSeqId ?? 0,
      warnings: asArray(rawMesh.warnings),
    },
    meshPeers: asArray(snapshot.meshPeers).map((peer) => ({
      ...peer,
      lastSeqId: peer.lastSeqId ?? peer.latestSeqId,
      lastSyncAt: peer.lastSyncAt ?? peer.lastSyncTime,
    })),
    activity: isRecord(snapshot.activity) ? snapshot.activity : undefined,
    lanAdvertisement: snapshot.lanAdvertisement,
    meshPolicy: isRecord(snapshot.meshPolicy) ? snapshot.meshPolicy : undefined,
    swarmJobs: normalizeSwarmJobs(snapshot.swarmJobs),
    transport: {
      dht: rawTransport.dht ?? rawTransport.activeDhtSessions ?? 0,
      natType:
        rawTransport.natType ?? rawTransport.detectedNatType ?? 'Unknown',
      overlay:
        rawTransport.overlay ?? rawTransport.activeOverlaySessions ?? 0,
    },
  };
};

export const getNetworkStats = async ({ includePeers = false } = {}) => {
  const query = includePeers ? '?includePeers=true' : '';
  return safeGet(`/network/stats${query}`, null);
};

// One server-side summary request shared by the footer and Network dashboard.
export const getSlskdnStats = async ({ includePeers = false } = {}) => {
  const snapshot = await getNetworkStats({ includePeers });
  return normalizeNetworkStats(snapshot);
};
