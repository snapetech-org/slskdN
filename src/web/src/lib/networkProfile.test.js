import fs from 'node:fs';
import path from 'node:path';
import YAML from 'yaml';
import { hasNetworkProfile, toggleNetworkProfile } from './networkProfile';

describe('Soulseek network profile', () => {
  it('matches the reduction profile and restores absent keys without restoring unrelated options', () => {
    const docs = fs.readFileSync(path.resolve('../../docs/runtime-feature-gating.md'), 'utf8');
    const profile = docs.split('## Explicit reduction profile')[1].split('```yaml')[1].split('```')[0];
    const initial = 'web:\n  port: 5030 # keep\n  authentication:\n    password: "private"\n';
    const changed = toggleNetworkProfile(initial);
    expect(hasNetworkProfile(changed)).toBe(true);
    expect(YAML.parse(changed)).toEqual({ ...YAML.parse(initial), ...YAML.parse(profile) });
    expect(changed.split('\n')[0]).not.toContain('private');
    const restored = toggleNetworkProfile(changed.replace('5030', '5035'));
    expect(restored).toContain('# keep');
    expect(YAML.parse(restored)).toEqual(YAML.parse(initial.replace('5030', '5035')));
  });

  it('retains spelling, comments and pre-existing choices through both operations', () => {
    const initial = 'DhtRendezvous:\n  LanOnly: false # keep\nfeature:\n  mesh: false\nsoulseek:\n  description: "Hello"\n';
    const changed = toggleNetworkProfile(initial);
    expect(changed).toContain('LanOnly: true # keep');
    expect(YAML.parse(changed).soulseek.description).toBe('');
    expect(YAML.parse(toggleNetworkProfile(changed))).toEqual(YAML.parse(initial));
  });

  it.each(['', '~', 'NULL', 'null', '""', '"null"'])('restores description semantics for %s', (input) => {
    const original = ('soulseek:\n  description: ' + input).trimEnd() + '\n';
    const changed = toggleNetworkProfile(original);
    expect(changed).toContain('description: ""');
    expect(toggleNetworkProfile(changed)).toEqual(original);
    expect(() => toggleNetworkProfile(changed.replace('description: ""', 'description:'))).toThrow();
  });

  it('keeps scalar spelling for credentials and identifiers outside the preset', () => {
    const original = 'web:\n  authentication:\n    password: 0000345\nother: 1e04\n';
    const reduced = toggleNetworkProfile(original);
    expect(reduced).toContain('password: 0000345');
    expect(reduced).toContain('other: 1e04');
    expect(toggleNetworkProfile(reduced)).toEqual(original);
  });

  it.each(['dht: false', 'dht: {}\nDhtRendezvous: {}', 'feature: { Mesh: true, mesh: false }',
    'web: &base { port: 8 }\nother: *base', 'dht: [', 'feature: { Mesh: "false" }', '---\n{}\n---\n{}',
  ])('rejects unsupported or ambiguous input %s', (text) => {
    expect(() => toggleNetworkProfile(text)).toThrow();
  });

  it('refuses to overwrite later changes and rejects damaged restore metadata', () => {
    const changed = toggleNetworkProfile('feature: {Mesh: true}');
    expect(() => toggleNetworkProfile(changed.replace('Mesh: false', 'Mesh: true'))).toThrow();
    expect(() => toggleNetworkProfile(changed.replace('[[', '[[' + '42,'))).toThrow();
  });
});
