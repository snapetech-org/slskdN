import { buildSetupHealthChecks } from './setupHealthCheck';
import { snapshotStatus } from './soulseekStatus';
import YAML from 'yaml';

const sensitiveKeyPattern =
  /(api[-_]?key|authorization|cookie|credential|jwt|pass(word)?|secret|session|token)/iu;

const redactString = (value) =>
  value.replace(
    /(api[-_]?key|authorization|password|secret|token)=([^&\s]+)/giu,
    '$1=[redacted]',
  );

export const redactDiagnosticValue = (value, key = '') => {
  if (sensitiveKeyPattern.test(key)) {
    return '[redacted]';
  }

  if (Array.isArray(value)) {
    return value.map((item) => redactDiagnosticValue(item));
  }

  if (value && typeof value === 'object') {
    return Object.entries(value).reduce((result, [entryKey, entryValue]) => {
      result[entryKey] = redactDiagnosticValue(entryValue, entryKey);
      return result;
    }, {});
  }

  if (typeof value === 'string') {
    return redactString(value);
  }

  return value;
};

export const buildDiagnosticBundle = ({
  browser = typeof window === 'undefined' ? undefined : window.navigator,
  generatedAt = new Date().toISOString(),
  location = typeof window === 'undefined' ? undefined : window.location,
  options = {},
  state = {},
} = {}) => {
  const setupHealth = buildSetupHealthChecks({
    options,
    state,
  });
  const web = options.web || options.Web || {};
  const https = web.https || web.Https || web.HTTPS || {};
  const authentication = web.authentication || web.Authentication || {};
  const rateLimiting = web.rateLimiting || web.rate_limiting || web.RateLimiting || {};
  const dht = options.dht || options.dhtRendezvous || options.DhtRendezvous || {};
  const connection = snapshotStatus(state);
  const bundle = {
    browser: {
      language: browser?.language,
      platform: browser?.platform,
    },
    generatedAt,
    location: {
      protocol: location?.protocol,
    },
    options: {
      dht: {
        enabled: Boolean(dht.enabled ?? dht.Enabled),
        lanOnly: Boolean(dht.lanOnly ?? dht.lan_only ?? dht.LanOnly),
      },
      web: {
        authenticationDisabled: Boolean(authentication.disabled ?? authentication.Disabled),
        httpsDisabled: Boolean(https.disabled ?? https.Disabled),
        rateLimitingEnabled: Boolean(rateLimiting.enabled ?? rateLimiting.Enabled),
      },
    },
    setupHealth: {
      checks: setupHealth.checks.map((item) => ({
        area: item.area,
        group: item.group,
        status: item.status,
      })),
      readiness: setupHealth.readiness,
      score: setupHealth.score,
      totals: setupHealth.totals,
    },
    state: {
      connected: connection.ready,
      phase: connection.phase,
    },
  };

  return YAML.stringify(bundle, {
    simpleKeys: true,
    sortMapEntries: false,
  });
};
