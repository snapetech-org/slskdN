import * as YAML from 'yaml';
import { setDownloadExclusionsInYaml } from '../../../lib/downloadFilters';

// The daemon binds YAML scalars as text. Do not parse plain passwords, IDs
// or keys as JS numbers. Retain the numeric tags for writing new form values.
const preserveNumbers = (tags) => tags.map((tag) =>
  /:(int|float)$/u.test(tag.tag) ? { ...tag, test: /(?!)/u } : tag);

const parseLines = (value = '') =>
  String(value)
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean);

const toNumber = (value, fallback) => {
  const parsed = Number.parseInt(value, 10);
  return Number.isFinite(parsed) ? parsed : fallback;
};

const setOptionalNumber = (document, path, value) => {
  const trimmed = String(value ?? '').trim();
  document.setIn(path, trimmed ? toNumber(trimmed, null) : null);
};

// A null result indicates that the live DHT settings no longer match the form.
export const serializePolicyChanges = ({
  changedFormKeys, dhtChanged, form, original, savedDhtPolicy, yaml,
}) => {
  const document = YAML.parseDocument(yaml || '{}', { customTags: preserveNumbers });
  if (document.errors.length) throw document.errors[0];
  const setChanged = (field, path, value) => {
    if (changedFormKeys.includes(field)) document.setIn(path, value);
  };
  const setOptionalChanged = (field, path) => {
    if (changedFormKeys.includes(field)) setOptionalNumber(document, path, form[field]);
  };

  if (form.webhookName.trim() && changedFormKeys.some((key) =>
    ['webhookName', 'webhookEvents', 'webhookUrl', 'webhookIgnoreCertificateErrors', 'webhookTimeout', 'webhookRetryAttempts'].includes(key))) {
    const base = ['integrations', 'webhooks', form.webhookName.trim()];
    const newWebhook = changedFormKeys.includes('webhookName');
    if (newWebhook || changedFormKeys.includes('webhookEvents')) document.setIn([...base, 'on'], parseLines(form.webhookEvents));
    if (newWebhook || changedFormKeys.includes('webhookUrl')) document.setIn([...base, 'call', 'url'], form.webhookUrl.trim());
    if (newWebhook || changedFormKeys.includes('webhookIgnoreCertificateErrors')) document.setIn([...base, 'call', 'ignore_certificate_errors'], form.webhookIgnoreCertificateErrors);
    if (newWebhook || changedFormKeys.includes('webhookTimeout')) document.setIn([...base, 'timeout'], toNumber(form.webhookTimeout, 5000));
    if (newWebhook || changedFormKeys.includes('webhookRetryAttempts')) document.setIn([...base, 'retry', 'attempts'], toNumber(form.webhookRetryAttempts, 1));
  }

  if (form.scriptName.trim() && changedFormKeys.some((key) =>
    ['scriptName', 'scriptEvents', 'scriptCommand', 'scriptExecutable', 'scriptArgs'].includes(key))) {
    const base = ['integrations', 'scripts', form.scriptName.trim()];
    const newScript = changedFormKeys.includes('scriptName');
    if (newScript || changedFormKeys.includes('scriptEvents')) document.setIn([...base, 'on'], parseLines(form.scriptEvents));
    if (newScript || changedFormKeys.includes('scriptCommand')) document.setIn([...base, 'run', 'command'], form.scriptCommand.trim());
    if (newScript || changedFormKeys.includes('scriptExecutable')) document.setIn([...base, 'run', 'executable'], form.scriptExecutable.trim());
    if (newScript || changedFormKeys.includes('scriptArgs')) document.setIn([...base, 'run', 'args'], form.scriptArgs.trim());
  }

  setChanged('uploadSlots', ['transfers', 'upload', 'slots'], toNumber(form.uploadSlots, 20));
  setChanged('uploadSpeedLimit', ['transfers', 'upload', 'speed_limit'], toNumber(form.uploadSpeedLimit, 0));
  setChanged('downloadSlots', ['transfers', 'download', 'slots'], toNumber(form.downloadSlots, 500));
  setChanged('downloadSpeedLimit', ['transfers', 'download', 'speed_limit'], toNumber(form.downloadSpeedLimit, 0));
  setChanged('downloadRetryIncomplete', ['transfers', 'download', 'retry', 'incomplete'], form.downloadRetryIncomplete);
  setChanged('downloadRetryAttempts', ['transfers', 'download', 'retry', 'attempts'], toNumber(form.downloadRetryAttempts, 1));
  setChanged('downloadRetryDelay', ['transfers', 'download', 'retry', 'delay'], toNumber(form.downloadRetryDelay, 5000));
  setChanged('downloadRetryMaxDelay', ['transfers', 'download', 'retry', 'max_delay'], toNumber(form.downloadRetryMaxDelay, 60000));
  setChanged('autoReplaceStuck', ['transfers', 'download', 'auto_replace_stuck'], form.autoReplaceStuck);
  setChanged('autoReplaceInterval', ['auto_replace', 'interval_seconds'], toNumber(form.autoReplaceInterval, 300));
  setChanged('autoReplaceThreshold', ['auto_replace', 'size_threshold_percent'], Number.parseFloat(form.autoReplaceThreshold) || 0);
  setChanged('autoReplaceMaxRetries', ['auto_replace', 'max_retries'], toNumber(form.autoReplaceMaxRetries, 3));
  setChanged('uploadScheduledLimitsEnabled', ['transfers', 'upload', 'scheduled_limits', 'enabled'], form.uploadScheduledLimitsEnabled);
  setChanged('downloadScheduledLimitsEnabled', ['transfers', 'download', 'scheduled_limits', 'enabled'], form.downloadScheduledLimitsEnabled);

  setChanged('enforceSecurity', ['web', 'enforce_security'], form.enforceSecurity);
  setChanged('allowRemoteNoAuth', ['web', 'allow_remote_no_auth'], form.allowRemoteNoAuth);
  setChanged('noAuth', ['web', 'authentication', 'disabled'], form.noAuth);
  setChanged('jwtTtl', ['web', 'authentication', 'jwt', 'ttl'], toNumber(form.jwtTtl, 3600000));
  if (changedFormKeys.includes('jwtKey') && form.jwtKey.trim()) {
    document.setIn(['web', 'authentication', 'jwt', 'key'], form.jwtKey.trim());
  }
  if (form.apiKeyName.trim() && changedFormKeys.some((key) =>
    ['apiKeyName', 'apiKeyValue', 'apiKeyRole', 'apiKeyCidr', 'apiKeyScopes'].includes(key))) {
    const base = ['web', 'authentication', 'api_keys', form.apiKeyName.trim()];
    const existingKey = document.getIn([...base, 'key']);
    if (form.apiKeyValue.trim() || (typeof existingKey === 'string' && existingKey.trim())) {
      if (changedFormKeys.includes('apiKeyValue') && form.apiKeyValue.trim()) {
        document.setIn([...base, 'key'], form.apiKeyValue.trim());
      }
      if (changedFormKeys.includes('apiKeyName') || changedFormKeys.includes('apiKeyRole')) document.setIn([...base, 'role'], form.apiKeyRole);
      if (changedFormKeys.includes('apiKeyName') || changedFormKeys.includes('apiKeyCidr')) document.setIn([...base, 'cidr'], form.apiKeyCidr.trim());
      if (changedFormKeys.includes('apiKeyName') || changedFormKeys.includes('apiKeyScopes')) document.setIn([...base, 'scopes'], form.apiKeyScopes.trim() || '*');
    }
  }
  setChanged('passthroughCidrs', ['web', 'authentication', 'passthrough', 'allowed_cidrs'], form.passthroughCidrs.trim());
  setChanged('httpsDisabled', ['web', 'https', 'disabled'], form.httpsDisabled);
  setChanged('httpsPort', ['web', 'https', 'port'], toNumber(form.httpsPort, 5031));
  setChanged('forceHttps', ['web', 'https', 'force'], form.forceHttps);
  setChanged('httpsCertificatePfx', ['web', 'https', 'certificate', 'pfx'], form.httpsCertificatePfx.trim());
  if (changedFormKeys.includes('httpsCertificatePassword') && form.httpsCertificatePassword.trim()) {
    document.setIn(
      ['web', 'https', 'certificate', 'password'],
      form.httpsCertificatePassword.trim(),
    );
  }
  setChanged('rateLimitEnabled', ['web', 'rate_limiting', 'enabled'], form.rateLimitEnabled);
  setChanged('rateLimitApi', ['web', 'rate_limiting', 'api_permit_limit'], toNumber(form.rateLimitApi, 200));
  setChanged('rateLimitApiWindow', ['web', 'rate_limiting', 'api_window_seconds'], toNumber(form.rateLimitApiWindow, 60));
  setChanged('rateLimitFederation', ['web', 'rate_limiting', 'federation_permit_limit'], toNumber(form.rateLimitFederation, 30));
  setChanged('rateLimitFederationWindow', ['web', 'rate_limiting', 'federation_window_seconds'], toNumber(form.rateLimitFederationWindow, 60));
  setChanged('rateLimitMesh', ['web', 'rate_limiting', 'mesh_gateway_permit_limit'], toNumber(form.rateLimitMesh, 60));
  setChanged('rateLimitMeshWindow', ['web', 'rate_limiting', 'mesh_gateway_window_seconds'], toNumber(form.rateLimitMeshWindow, 60));

  setChanged('searchFilterRequest', ['filters', 'search', 'request'], parseLines(form.searchFilterRequest));
  if (changedFormKeys.includes('downloadFilterExclude')) setDownloadExclusionsInYaml(document, form.downloadFilterExclude);
  setChanged('searchRetentionMaxAgeDays', ['filters', 'search_retention', 'max_age_days'], toNumber(form.searchRetentionMaxAgeDays, 30));
  setChanged('searchRetentionMaxCount', ['filters', 'search_retention', 'max_count'], toNumber(form.searchRetentionMaxCount, 1000));
  setChanged('searchRetentionCleanupInterval', ['filters', 'search_retention', 'cleanup_interval_seconds'], toNumber(form.searchRetentionCleanupInterval, 86400));
  setChanged('blacklistEnabled', ['blacklist', 'enabled'], form.blacklistEnabled);
  setChanged('blacklistFile', ['blacklist', 'file'], form.blacklistFile.trim());
  if (changedFormKeys.some((key) => key.startsWith('dht'))) {
    const normalize = (name) => String(name).replace(/[_-]/gu, '').toLowerCase();
    const yamlKey = (mapping, fallback, names = [normalize(fallback)]) => {
      const matches = mapping?.items?.filter(({ key }) => names.includes(normalize(key.value))) || [];
      if (matches.length > 1) throw new Error('Duplicate DHT settings');
      return matches[0]?.key.value || fallback;
    };
    const root = yamlKey(document.contents, 'dht', ['dht', 'dhtrendezvous']);
    const dhtPath = (key) => [root, yamlKey(document.get(root), key)];
    if (dhtChanged && (
      (document.getIn(dhtPath('enabled')) ?? true) !== savedDhtPolicy.dhtEnabled ||
      (document.getIn(dhtPath('lan_only')) ?? false) !== savedDhtPolicy.dhtLanOnly
    )) {
      return null;
    }
    setChanged('dhtEnabled', dhtPath('enabled'), form.dhtEnabled);
    setChanged('dhtLanOnly', dhtPath('lan_only'), form.dhtLanOnly);
    setChanged('dhtOverlayPort', dhtPath('overlay_port'), toNumber(form.dhtOverlayPort, 50305));
    setChanged('dhtPort', dhtPath('dht_port'), toNumber(form.dhtPort, 50300));
    if (form.dhtBootstrapRouters !== original.dhtBootstrapRouters) {
      const routers = parseLines(form.dhtBootstrapRouters);
      if (routers.length) document.setIn(dhtPath('bootstrap_routers'), routers);
      else document.deleteIn(dhtPath('bootstrap_routers'));
    }
    setChanged('dhtAnnounceIntervalSeconds', dhtPath('announce_interval_seconds'), toNumber(form.dhtAnnounceIntervalSeconds, 900));
  }
  setChanged('featureScenePodBridge', ['feature', 'scene_pod_bridge'], form.featureScenePodBridge);
  setChanged('rescueModeEnabled', ['rescue_mode', 'enabled'], form.rescueModeEnabled);
  setChanged('rescueModeMaxQueueSeconds', ['rescue_mode', 'max_queue_time_seconds'], toNumber(form.rescueModeMaxQueueSeconds, 1800));
  setChanged('searchIncomingConcurrency', ['throttling', 'search', 'incoming', 'concurrency'], toNumber(form.searchIncomingConcurrency, 10));
  setChanged('searchIncomingCircuitBreaker', ['throttling', 'search', 'incoming', 'circuit_breaker'], toNumber(form.searchIncomingCircuitBreaker, 500));
  setChanged('searchIncomingResponseFileLimit', ['throttling', 'search', 'incoming', 'response_file_limit'], toNumber(form.searchIncomingResponseFileLimit, 500));

  setOptionalChanged('retentionSearch', ['retention', 'search']);
  setChanged('eventsRetention', ['retention', 'events'], toNumber(form.eventsRetention, 30));
  setChanged('logRetention', ['retention', 'logs'], toNumber(form.logRetention, 14));
  setOptionalChanged('retentionUploadSucceeded', ['retention', 'transfers', 'upload', 'succeeded']);
  setOptionalChanged('retentionUploadErrored', ['retention', 'transfers', 'upload', 'errored']);
  setOptionalChanged('retentionUploadCancelled', ['retention', 'transfers', 'upload', 'cancelled']);
  setOptionalChanged('retentionDownloadSucceeded', ['retention', 'transfers', 'download', 'succeeded']);
  setOptionalChanged('retentionDownloadErrored', ['retention', 'transfers', 'download', 'errored']);
  setOptionalChanged('retentionDownloadCancelled', ['retention', 'transfers', 'download', 'cancelled']);
  setOptionalChanged('fileCompleteRetention', ['retention', 'files', 'complete']);
  setOptionalChanged('fileIncompleteRetention', ['retention', 'files', 'incomplete']);
  setChanged('shareProbeMediaAttributes', ['shares', 'probe_media_attributes'], form.shareProbeMediaAttributes);
  setChanged('shareCacheWorkers', ['shares', 'cache', 'workers'], toNumber(form.shareCacheWorkers, 4));
  setOptionalChanged('shareCacheRetention', ['shares', 'cache', 'retention']);

  return document.toString({ lineWidth: 0 });
};
