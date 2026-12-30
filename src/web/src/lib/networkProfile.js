import YAML from 'yaml';

// This is the ordered v1 schema. Never derive paths from the restore comment.
const switches = [
  'feature.Mesh', 'feature.Dht', 'feature.Pods', 'feature.SocialFederation',
  'feature.VirtualSoulfind', 'feature.MultiSourceDownloads', 'feature.MeshPublishAvailability',
  'feature.MeshParallelSearch', 'feature.IdentityFriends', 'lan_discovery.advertise',
  'dht.enabled', 'dht.lan_only', 'dht.enable_stun', 'mesh.enable_dht', 'mesh.enable_overlay',
  'mesh.enable_stun', 'mesh.enable_soulseek_capability_handshake',
  'mesh.enable_soulseek_rendezvous', 'mesh.probe_soulseek_rendezvous_capabilities',
  'overlay.enable', 'overlay_data.enable', 'virtualSoulfindV2.enabled', 'signalSystem.enabled',
  'signalSystem.meshChannel.enabled', 'signalSystem.btExtensionChannel.enabled',
  'soulseek.description',
].map((key) => ({
  path: key.split('.'),
  value: key === 'soulseek.description' ? '' : key === 'dht.lan_only',
}));

// Unquoted nulls select the daemon default. Quoting the same text overrides it.
const usesDefault = (value, style) =>
  !['QUOTE_SINGLE', 'QUOTE_DOUBLE'].includes(style) && /^(?:null|~|)$/i.test(value);

const marker = '# slskdN network profile v1 ';
export const hasNetworkProfile = (text) => text?.startsWith(marker) ?? false;
const norm = (key) => key.replace(/[_-]/g, '').toLowerCase();
const reject = () => { throw new Error('Incompatible network profile'); };

function resolve(document, path) {
  const keys = [];
  let node = document.contents;
  for (const key of path) {
    if (node === undefined) break;
    if (!YAML.isMap(node)) reject();
    const matches = node.items.filter(({ key: field }) => {
      if (!YAML.isScalar(field) || typeof field.value !== 'string' || field.value === '<<') reject();
      const name = norm(field.value);
      return norm(key) === name || (keys.length === 0 && key === 'dht' && name === 'dhtrendezvous');
    });
    if (matches.length > 1) reject();
    if (!matches.length) break;
    keys.push(matches[0].key.value);
    node = matches[0].value;
  }
  const depth = keys.length;
  if (depth === path.length && !YAML.isScalar(node)) reject();
  return { keys: keys.concat(path.slice(depth)), depth, original: node?.value, style: node?.type };
}

// Stage changes in the editor. The ordinary administrator validation, version
// check and explicit Save still apply. No browser storage or second write path.
export function toggleNetworkProfile(text) {
  const restoring = hasNetworkProfile(text);
  const newline = text.indexOf('\n');
  const source = restoring ? text.slice(newline + 1) : text;
  if (source.includes('# slskdN network profile')) reject();
  // The daemon binds scalar text. The default JS YAML schema turns values
  // such as 0000345 into numbers, changing unrelated passwords and IDs.
  const doc = YAML.parseDocument(source, { schema: 'failsafe' });
  if (doc.errors.length || doc.warnings.length) reject();
  if (!doc.contents) doc.contents = doc.createNode({});
  YAML.visit(doc, { Node(_, item) { if (item.anchor || YAML.isAlias(item) || item.tag) reject(); } });
  const fields = switches.map(({ path, value }) => {
    const field = resolve(doc, path);
    if (field.depth === path.length && typeof value === 'boolean') {
      if (field.style !== 'PLAIN' || !/^(true|false)$/i.test(field.original)) reject();
      field.original = field.original.toLowerCase() === 'true';
    }
    return { ...field, value };
  });
  if (restoring) {
    const saved = JSON.parse(text.slice(marker.length, newline));
    if (!Array.isArray(saved) || saved.length !== fields.length) reject();
    fields.forEach(({ keys, original, style, value }, i) => {
      const entry = saved[i];
      if (original !== value || !Array.isArray(entry)) reject();
      if (value === '' && usesDefault(original, style)) reject();
      const [depth, previous, mode] = entry;
      if (!Number.isInteger(depth) || depth < 0 || depth > keys.length) reject();
      if (depth === keys.length) {
        if (typeof previous !== typeof value || entry.length > 3) reject();
        if (entry.length === 3 && (mode !== 'default' || value !== '' || !usesDefault(previous, 'PLAIN'))) reject();
        doc.setIn(keys, String(previous));
        if (mode === 'default') doc.getIn(keys, true).type = 'PLAIN';
      } else {
        if (entry.length !== 1) reject();
        doc.deleteIn(keys);
        for (let n = keys.length - 1; n > depth; n -= 1) {
          const parent = keys.slice(0, n);
          if (doc.getIn(parent)?.items?.length === 0) doc.deleteIn(parent);
        }
      }
    });
    return doc.toString({ lineWidth: 0 });
  }

  // Save only the controlled scalar values and missing-parent depths. Never
  // duplicate the configuration, authentication settings or arbitrary YAML.
  const saved = fields.map(({ keys, depth, original, style, value }) => {
    if (depth === keys.length && typeof original !== typeof value) reject();
    doc.setIn(keys, String(value));
    // An empty plain scalar means "use the default" to the daemon.
    if (value === '') doc.getIn(keys, true).type = 'QUOTE_DOUBLE';
    if (depth !== keys.length) return [depth];
    if (value === '' && usesDefault(original, style)) return [depth, original, 'default'];
    return [depth, original];
  });
  return marker + JSON.stringify(saved) + '\n' + doc.toString({ lineWidth: 0 });
}
