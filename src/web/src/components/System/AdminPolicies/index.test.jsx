import '@testing-library/jest-dom';
import * as optionsApi from '../../../lib/options';
import AdminPolicies from './index';
import React from 'react';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import YAML from 'yaml';

vi.mock('../../../lib/options', () => ({
  getYaml: vi.fn(),
  updateDhtPolicy: vi.fn(),
  updateYaml: vi.fn(),
}));

const renderPolicies = (options = {}) =>
  render(
    <AdminPolicies
      options={{
        remoteConfiguration: true,
        ...options,
      }}
    />,
  );

describe('AdminPolicies', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it.each([
    ['Disable public DHT discovery', { enabled: true, lanOnly: true }],
    ['Enable DHT rendezvous', { enabled: false, lanOnly: false }],
  ])('writes only the requested DHT switch for %s', async (label, change) => {
    const user = userEvent.setup();
    optionsApi.updateDhtPolicy.mockResolvedValue({ restartRequired: true });
    renderPolicies();
    expect(screen.getByLabelText('Enable DHT rendezvous')).toBeChecked();
    expect(screen.getByLabelText('Disable public DHT discovery')).not.toBeChecked();
    await user.click(screen.getByLabelText(label));
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));
    await waitFor(() => expect(optionsApi.updateDhtPolicy).toHaveBeenCalledWith({ ...change, expectedEnabled: true, expectedLanOnly: false }));
    expect(optionsApi.getYaml).not.toHaveBeenCalled();
    expect(optionsApi.updateYaml).not.toHaveBeenCalled();
    expect(screen.getByText(/Restart-signalled options still require a daemon restart/)).toBeInTheDocument();
  });

  it('keeps the draft and reports a conflict when another tab saved first', async () => {
    const user = userEvent.setup();
    optionsApi.updateDhtPolicy.mockRejectedValueOnce({ response: { data: { code: 'dht.policy-changed' } } });
    renderPolicies();
    await user.click(screen.getByLabelText('Enable DHT rendezvous'));
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));
    expect(await screen.findByText(/Settings changed. Reload the page/u)).toBeInTheDocument();
    expect(screen.getByLabelText('Enable DHT rendezvous')).not.toBeChecked();
    expect(optionsApi.updateYaml).not.toHaveBeenCalled();
  });

  it('preserves comments and existing DHT aliases in mixed saves', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValueOnce({
      version: '"revision"',
      yaml: 'DhtRendezvous:\n  LanOnly: false # retain\n  custom: 17\n',
    });
    optionsApi.updateYaml.mockResolvedValueOnce({});
    renderPolicies();
    await user.click(screen.getByLabelText('Disable public DHT discovery'));
    await user.clear(screen.getByLabelText('Global upload slots'));
    await user.type(screen.getByLabelText('Global upload slots'), '22');
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));
    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledOnce());
    const { version, yaml } = optionsApi.updateYaml.mock.calls[0][0];
    expect(version).toBe('"revision"');
    expect(yaml).toContain('# retain');
    const saved = YAML.parse(yaml);
    expect(saved.DhtRendezvous).toEqual({ LanOnly: true, custom: 17 });
    expect(saved.dht).toBeUndefined();
    expect(saved.transfers.upload.slots).toBe(22);
  });

  it('keeps numeric-looking identifiers and passwords intact when saving another policy', async () => {
    const user = userEvent.setup();
    const yaml = 'web:\n  authentication:\n    password: 0000345 # retain\ncustom:\n  002: 1e04\n  id: 123456789012345678901234567890\n';
    optionsApi.getYaml.mockResolvedValueOnce({ yaml, version: '"original"' });
    optionsApi.updateYaml.mockResolvedValueOnce({});
    renderPolicies();
    await user.clear(screen.getByLabelText('Global upload slots'));
    await user.type(screen.getByLabelText('Global upload slots'), '23');
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));
    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledOnce());
    const update = optionsApi.updateYaml.mock.calls[0][0];
    expect(update.version).toBe('"original"');
    expect(update.yaml).toContain(yaml);
    expect(YAML.parse(update.yaml).transfers.upload.slots).toBe(23);
  });

  it('refuses a mixed update if the DHT switch changed since the form loaded', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValueOnce({ yaml: 'dht:\n  enabled: false\n', version: '"newer"' });
    renderPolicies();
    await user.click(screen.getByLabelText('Disable public DHT discovery'));
    await user.clear(screen.getByLabelText('Global upload slots'));
    await user.type(screen.getByLabelText('Global upload slots'), '22');
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));
    expect(await screen.findByText('Settings changed. Reload the page before saving again.')).toBeInTheDocument();
    expect(optionsApi.updateYaml).not.toHaveBeenCalled();
    expect(optionsApi.updateDhtPolicy).not.toHaveBeenCalled();
  });

  it('writes only the changed policy field and preserves other YAML values', async () => {
    const user = userEvent.setup();
    const existing = {
      custom: { keep: true },
      dht: { dht_port: 4999, announce_interval_seconds: 77 },
      transfers: { upload: { slots: 20, speed_limit: 333 } },
    };
    optionsApi.getYaml.mockResolvedValue({ yaml: YAML.stringify(existing), version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies({ transfers: { upload: { slots: 20, speedLimit: 11 } } });

    await user.clear(screen.getByLabelText('Global upload slots'));
    await user.type(screen.getByLabelText('Global upload slots'), '22');
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));

    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    expect(YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml)).toEqual({
      ...existing,
      transfers: { upload: { slots: 22, speed_limit: 333 } },
    });
  });

  it('lets an administrator turn off public discovery when broad YAML editing is disabled and another policy is incomplete', async () => {
    const user = userEvent.setup();
    optionsApi.updateDhtPolicy.mockResolvedValue({ restartRequired: true });
    render(<AdminPolicies options={{ remoteConfiguration: false, blacklist: { enabled: true } }} />);

    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    await user.click(screen.getByLabelText('Enable DHT rendezvous'));
    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    const saveDht = screen.getByRole('button', { name: 'Save DHT' });
    expect(saveDht).toBeEnabled();
    await user.click(saveDht);

    await waitFor(() => expect(optionsApi.updateDhtPolicy).toHaveBeenCalledWith({
      expectedEnabled: true,
      expectedLanOnly: false,
      enabled: false,
      lanOnly: false,
    }));
    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    expect(optionsApi.getYaml).not.toHaveBeenCalled();
    expect(optionsApi.updateYaml).not.toHaveBeenCalled();
    expect(screen.getByText(/Restart-signalled options still require a daemon restart/)).toBeInTheDocument();
  });

  it('labels the narrow save as Save DHT when broad YAML editing is disabled', async () => {
    const user = userEvent.setup();
    optionsApi.updateDhtPolicy.mockResolvedValue({ restartRequired: true });
    render(<AdminPolicies options={{ remoteConfiguration: false }} />);

    await user.click(screen.getByLabelText('Enable DHT rendezvous'));
    const save = screen.getByRole('button', { name: 'Save DHT' });
    expect(save).toBeEnabled();
    await user.click(save);

    await waitFor(() => expect(optionsApi.updateDhtPolicy).toHaveBeenCalledWith({
      expectedEnabled: true,
      expectedLanOnly: false,
      enabled: false,
      lanOnly: false,
    }));
    expect(optionsApi.getYaml).not.toHaveBeenCalled();
    expect(optionsApi.updateYaml).not.toHaveBeenCalled();
    expect(screen.getByText(/Restart-signalled options still require a daemon restart/)).toBeInTheDocument();
  });

  it('saves a DHT-only change while preserving an incomplete webhook draft', async () => {
    const user = userEvent.setup();
    optionsApi.updateDhtPolicy.mockResolvedValue({ restartRequired: true });
    renderPolicies();

    const webhookName = screen.getByLabelText('Webhook policy name');
    await user.type(webhookName, 'ops');
    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    expect(screen.getByText('Webhook settings need a target URL.')).toBeInTheDocument();

    await user.click(screen.getByLabelText('Enable DHT rendezvous'));
    const save = screen.getByRole('button', { name: 'Save DHT' });
    expect(save).toBeEnabled();
    await user.click(save);

    await waitFor(() => expect(optionsApi.updateDhtPolicy).toHaveBeenCalledWith({
      expectedEnabled: true,
      expectedLanOnly: false,
      enabled: false,
      lanOnly: false,
    }));
    expect(webhookName).toHaveValue('ops');
    expect(screen.getByText('Webhook settings need a target URL.')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    expect(optionsApi.getYaml).not.toHaveBeenCalled();
    expect(optionsApi.updateYaml).not.toHaveBeenCalled();
    expect(screen.getByText(/Restart-signalled options still require a daemon restart/)).toBeInTheDocument();
  });

  it('surfaces the broad operator policy groups without exposing configured secrets', () => {
    renderPolicies({
      integrations: {
        webhooks: {
          notify: {
            call: {
              url: 'https://hooks.example/slskdn',
            },
            on: ['DownloadFileComplete'],
            retry: {
              attempts: 3,
            },
          },
        },
        scripts: {
          local: {
            on: ['All'],
            run: {
              command: './hook.sh',
            },
          },
        },
      },
      web: {
        authentication: {
          apiKeys: {
            automation: {
              key: 'existing-api-key-secret',
            },
          },
          jwt: {
            key: 'existing-jwt-secret',
          },
        },
        https: {
          certificate: {
            password: 'existing-pfx-secret',
          },
        },
      },
    });

    expect(screen.getByText('Actions: Webhooks and Scripts')).toBeInTheDocument();
    expect(screen.getByText('Transfer Policy')).toBeInTheDocument();
    expect(screen.getByText('Security and Access')).toBeInTheDocument();
    expect(screen.getByText('Search and Network Policy')).toBeInTheDocument();
    expect(screen.getByText('Retention and Storage')).toBeInTheDocument();
    expect(screen.getByText('JWT Key Set')).toBeInTheDocument();
    expect(screen.getByText('API Key Set')).toBeInTheDocument();
    expect(screen.getByText('Certificate Password Set')).toBeInTheDocument();
    expect(screen.queryByText('existing-api-key-secret')).not.toBeInTheDocument();
    expect(screen.queryByText('existing-jwt-secret')).not.toBeInTheDocument();
    expect(screen.queryByText('existing-pfx-secret')).not.toBeInTheDocument();
  });

  it('saves guided policy settings to YAML through the options API', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: 'web:\n  authentication: {}\n', version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies();

    await user.type(screen.getByLabelText('Webhook policy name'), 'ops');
    await user.type(
      screen.getByLabelText('Webhook target URL'),
      'https://hooks.example/slskdn',
    );
    await user.type(
      screen.getByLabelText('Webhook event names'),
      'DownloadFileComplete\nPrivateMessageReceived',
    );
    await user.click(screen.getByLabelText('Ignore webhook certificate errors'));
    await user.type(screen.getByLabelText('Script policy name'), 'local');
    await user.type(screen.getByLabelText('Script command'), './hook.sh');
    await user.type(screen.getByLabelText('API key replacement value'), 'new-api-key-secret');
    await user.type(screen.getByLabelText('API key policy name'), 'automation');
    await user.type(screen.getByLabelText('JWT replacement key'), 'new-jwt-secret');
    await user.click(screen.getByLabelText('Enforce web security hardening'));
    await user.click(screen.getByLabelText('Enable auto replace stuck downloads'));
    await user.click(screen.getByLabelText('Disable public DHT discovery'));
    await user.click(screen.getByLabelText('Probe share media attributes'));
    await user.type(
      screen.getByLabelText('Global download exclusions'),
      'acapella\ninstrumental\na cappella',
    );

    await user.click(screen.getByRole('button', { name: 'Save YAML' }));

    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const yaml = optionsApi.updateYaml.mock.calls[0][0].yaml;
    const saved = YAML.parse(yaml);

    expect(saved.integrations.webhooks.ops.on).toEqual([
      'DownloadFileComplete',
      'PrivateMessageReceived',
    ]);
    expect(saved.integrations.webhooks.ops.call.url).toBe(
      'https://hooks.example/slskdn',
    );
    expect(saved.integrations.webhooks.ops.call.ignore_certificate_errors).toBe(
      true,
    );
    expect(saved.integrations.scripts.local.run.command).toBe('./hook.sh');
    expect(saved.transfers.download.auto_replace_stuck).toBe(true);
    expect(saved.scheduled_limits).toBeUndefined();
    expect(saved.transfers?.upload?.scheduled_limits).toBeUndefined();
    expect(saved.transfers?.download?.scheduled_limits).toBeUndefined();
    expect(saved.filters.search_retention).toBeUndefined();
    expect(saved.filters.download.exclude).toEqual([
      'acapella',
      'instrumental',
      'a cappella',
    ]);
    expect(saved.features).toBeUndefined();
    expect(saved.feature).toBeUndefined();
    expect(saved.web.enforce_security).toBe(true);
    expect(saved.web.authentication.jwt.key).toBe('new-jwt-secret');
    expect(saved.web.authentication.api_keys.automation.key).toBe(
      'new-api-key-secret',
    );
    expect(saved.dht.lan_only).toBe(true);
    expect(saved.dht.dht_port).toBeUndefined();
    expect(saved.dht.bootstrap_routers).toBeUndefined();
    expect(saved.shares.probe_media_attributes).toBe(false);
    expect(saved.retention).toBeUndefined();
  });

  it('requires a key value before saving a new API key policy', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: 'web:\n  authentication: {}\n', version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies();

    await user.clear(screen.getByLabelText('API key policy name'));
    await user.type(screen.getByLabelText('API key policy name'), 'automation');
    await user.clear(screen.getByLabelText('API key scopes'));
    await user.type(screen.getByLabelText('API key scopes'), 'search:read');

    const save = screen.getByRole('button', { name: 'Save YAML' });
    expect(save).toBeDisabled();
    expect(
      screen.getByText('A new API key needs a name and value before its policy can be saved.'),
    ).toBeInTheDocument();

    await user.type(screen.getByLabelText('API key replacement value'), 'new-api-key-secret');
    expect(save).toBeEnabled();
    await user.click(save);

    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const saved = YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml);
    expect(saved.web.authentication.api_keys.automation).toMatchObject({
      key: 'new-api-key-secret',
      role: 'ReadOnly',
      scopes: 'search:read',
    });
  });

  it('requires a replacement value before adding API policy under a new name', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: `
web:
  authentication:
    api_keys:
      automation:
        key: existing-api-key-secret
`, version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies({
      web: {
        authentication: {
          apiKeys: {
            automation: { key: 'existing-api-key-secret' },
          },
        },
      },
    });

    const name = screen.getByLabelText('API key policy name');
    expect(name).toHaveAttribute('id', 'api-keys');
    await user.clear(name);
    await user.type(name, 'replacement');

    const save = screen.getByRole('button', { name: 'Save YAML' });
    expect(save).toBeDisabled();
    expect(
      screen.getByText(
        'Enter a key value before adding API key settings under a different name.',
      ),
    ).toBeInTheDocument();

    await user.type(screen.getByLabelText('API key replacement value'), 'replacement-secret');
    await user.click(save);
    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const saved = YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml);
    expect(saved.web.authentication.api_keys).toEqual({
      automation: { key: 'existing-api-key-secret' },
      replacement: {
        cidr: '127.0.0.1/32,::1/128',
        key: 'replacement-secret',
        role: 'ReadOnly',
        scopes: '*',
      },
    });
  });

  it('shows save errors and keeps the policy form available for retry', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: 'web:\n  authentication: {}\n', version: '"revision"' });
    optionsApi.updateYaml
      .mockRejectedValueOnce({ response: { data: 'Configuration was rejected.' } })
      .mockResolvedValueOnce({});
    renderPolicies();

    const save = screen.getByRole('button', { name: 'Save YAML' });
    await user.click(save);
    expect(await screen.findByText('The request failed. Try again.')).toBeInTheDocument();
    expect(save).toBeEnabled();

    await user.click(save);
    expect(await screen.findByText(
      'Policy settings saved to YAML. Restart-signalled options still require a daemon restart.',
    )).toBeInTheDocument();
  });

  it('blocks empty required integer fields instead of silently using defaults', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: 'transfers:\n  upload:\n    slots: 12\n', version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies({
      transfers: {
        upload: { slots: 12 },
      },
    });

    await user.clear(screen.getByLabelText('Global upload slots'));

    const save = screen.getByRole('button', { name: 'Save YAML' });
    expect(save).toBeDisabled();
    expect(screen.getByText('Upload slots must be a whole number.')).toBeInTheDocument();

    await user.type(screen.getByLabelText('Global upload slots'), '16');
    expect(save).toBeEnabled();
    await user.click(save);
    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));

    const saved = YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml);
    expect(saved.transfers.upload.slots).toBe(16);
  });

  it('does not invent empty webhook or script policies when saving other settings', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: 'web:\n  authentication: {}\n', version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies();

    expect(screen.getByLabelText('Webhook policy name')).toHaveValue('');
    expect(screen.getByLabelText('Script policy name')).toHaveValue('');

    await user.click(screen.getByRole('button', { name: 'Save YAML' }));

    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const saved = YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml);

    expect(saved.integrations).toBeUndefined();
  });

  it('does not emit invalid legacy auto-replace defaults or an empty API key', async () => {
    const user = userEvent.setup();
    optionsApi.getYaml.mockResolvedValue({ yaml: `
auto_replace:
  size_threshold_percent: 0
web:
  authentication: {}
`, version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies({
      autoReplace: {
        sizeThresholdPercent: 0,
      },
      web: {
        authentication: {
          apiKeys: {},
        },
      },
    });

    await user.clear(screen.getByLabelText('Incoming search concurrency'));
    await user.type(screen.getByLabelText('Incoming search concurrency'), '12');
    await user.click(screen.getByRole('button', { name: 'Save YAML' }));

    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const saved = YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml);

    expect(saved.auto_replace.size_threshold_percent).toBe(0);
    expect(saved.transfers?.download?.auto_replace_threshold).toBeUndefined();
    expect(saved.transfers?.download?.auto_replace_interval).toBeUndefined();
    expect(saved.web.authentication.api_keys).toBeUndefined();
    expect(saved.throttling.search.incoming.concurrency).toBe(12);
  });

  it('preserves an existing API key when no replacement is supplied', async () => {
    const user = userEvent.setup();
    const existingKey = 'existing-api-key-secret';
    optionsApi.getYaml.mockResolvedValue({ yaml: `
web:
  authentication:
    api_keys:
      automation:
        key: ${existingKey}
`, version: '"revision"' });
    optionsApi.updateYaml.mockResolvedValue({});
    renderPolicies({
      web: {
        authentication: {
          apiKeys: {
            automation: {
              key: existingKey,
            },
          },
        },
      },
    });

    await user.click(screen.getByRole('button', { name: 'Save YAML' }));

    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const saved = YAML.parse(optionsApi.updateYaml.mock.calls[0][0].yaml);

    expect(saved.web.authentication.api_keys.automation.key).toBe(existingKey);
  });

  it('requires complete webhook and script policy drafts', async () => {
    const user = userEvent.setup();
    renderPolicies();

    await user.type(screen.getByLabelText('Webhook policy name'), 'ops');
    await user.type(screen.getByLabelText('Script policy name'), 'local');

    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    expect(screen.getByText('Webhook settings need a target URL.')).toBeInTheDocument();
    expect(
      screen.getByText('Script settings need either a command or an executable.'),
    ).toBeInTheDocument();
  });

  it('allows loopback-only no-auth without passthrough CIDRs', () => {
    renderPolicies({
      web: {
        allowRemoteNoAuth: false,
        authentication: {
          disabled: true,
        },
      },
    });

    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeEnabled();
    expect(
      screen.queryByText('Remote no-auth mode needs an explicit CIDR allowlist.'),
    ).not.toBeInTheDocument();
  });

  it('still requires a CIDR allowlist for remote no-auth', () => {
    renderPolicies({
      web: {
        allowRemoteNoAuth: true,
        authentication: {
          disabled: true,
        },
      },
    });

    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();
    expect(
      screen.getByText('Remote no-auth mode needs an explicit CIDR allowlist.'),
    ).toBeInTheDocument();
  });

  it('keeps general save disabled when remote configuration is off until a DHT switch changes', async () => {
    const user = userEvent.setup();
    render(<AdminPolicies options={{ remoteConfiguration: false }} />);

    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeDisabled();

    await user.click(screen.getByLabelText('Disable public DHT discovery'));
    expect(screen.getByRole('button', { name: 'Save DHT' })).toBeEnabled();
  });

  it('allows saving when HTTPS uses the generated certificate', () => {
    renderPolicies({
      web: {
        https: {
          disabled: false,
          certificate: {
            pfx: '',
          },
        },
      },
    });

    expect(screen.getByRole('button', { name: 'Save YAML' })).toBeEnabled();
    expect(screen.queryByText('HTTPS needs a certificate PFX path.')).not.toBeInTheDocument();
  });
});
