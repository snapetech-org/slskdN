import EditModal from './EditModal';
import React from 'react';
import userEvent from '@testing-library/user-event';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import {
  getYaml,
  getYamlLocation,
  updateYaml,
  validateYaml,
} from '../../../lib/options';

vi.mock('../../../lib/options', () => ({
  getYaml: vi.fn(),
  getYamlLocation: vi.fn(),
  updateYaml: vi.fn(),
  validateYaml: vi.fn(),
}));

vi.mock('../../Shared/CodeEditor', () => ({
  default: ({ onChange, value }) => (
    <textarea
      aria-label="Options YAML"
      onChange={(event) => onChange(event.target.value)}
      value={value || ''}
    />
  ),
}));

describe('EditModal', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    getYaml.mockResolvedValue({ version: '"saved"', yaml: 'remote_configuration: true\n' });
    getYamlLocation.mockResolvedValue('/etc/slskd/slskd.yml');
    validateYaml.mockResolvedValue('');
    updateYaml.mockResolvedValue({});
  });

  it('saves changed YAML when validation returns an empty HTTP 200 body', async () => {
    const onClose = vi.fn();
    const yaml = 'soulseek:\n  username: example\n  password: example\n';
    render(<EditModal onClose={onClose} open theme="dark" />);

    fireEvent.change(await screen.findByLabelText('Options YAML'), {
      target: { value: yaml },
    });
    fireEvent.click(screen.getByRole('button', { name: 'Save' }));

    await waitFor(() => expect(onClose).toHaveBeenCalledOnce());
    expect(updateYaml).toHaveBeenCalledExactlyOnceWith({ version: '"saved"', yaml });
    expect(screen.queryByText('The request failed. Try again.')).not.toBeInTheDocument();
  });

  it('does not save when the current validation response reports an error', async () => {
    validateYaml.mockResolvedValue('invalid yaml');

    render(
      <EditModal
        onClose={vi.fn()}
        open
        theme="dark"
      />,
    );

    fireEvent.change(await screen.findByLabelText('Options YAML'), {
      target: { value: 'remote_configuration: [' },
    });
    fireEvent.click(screen.getByText('Save'));

    await waitFor(() => {
      expect(validateYaml).toHaveBeenCalledWith({
        yaml: 'remote_configuration: [',
      });
    });
    expect(updateYaml).not.toHaveBeenCalled();
    expect(await screen.findByText(/The request failed\. Try again\./)).toBeInTheDocument();
  });

  it('renders structured update errors as stable text', async () => {
    updateYaml.mockRejectedValue({
      response: {
        data: {
          detail: 'Remote configuration is read-only',
          status: 400,
          title: 'Bad Request',
        },
      },
    });

    render(
      <EditModal
        onClose={vi.fn()}
        open
        theme="dark"
      />,
    );

    fireEvent.change(await screen.findByLabelText('Options YAML'), {
      target: { value: 'remote_configuration: false\n' },
    });
    fireEvent.click(screen.getByText('Save'));

    expect(await screen.findByText(/The request failed\. Try again\./))
      .toBeInTheDocument();
  });

  it('shows validation request failures and blocks saving invalid YAML', async () => {
    validateYaml.mockRejectedValue(new Error('YAML validator unavailable'));
    render(
      <EditModal
        onClose={vi.fn()}
        open
        theme="dark"
      />,
    );

    fireEvent.change(await screen.findByLabelText('Options YAML'), {
      target: { value: 'feature: true\n' },
    });

    expect(await screen.findByText(/The request failed\. Try again\./))
      .toBeInTheDocument();
    fireEvent.click(screen.getByText('Save'));

    await waitFor(() => expect(validateYaml).toHaveBeenCalledWith({
      yaml: 'feature: true\n',
    }));
    expect(updateYaml).not.toHaveBeenCalled();
  });

  it('shows the remote options load error and retries in the dialog', async () => {
    const user = userEvent.setup();
    getYaml.mockRejectedValueOnce({
      response: { data: { detail: 'Options file unavailable', status: 503 } },
    });
    render(
      <EditModal
        onClose={vi.fn()}
        open
        theme="dark"
      />,
    );

    expect(await screen.findByText('The request failed. Try again.'))
      .toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: 'Retry Options' }));

    expect(await screen.findByLabelText('Options YAML'))
      .toHaveValue('remote_configuration: true\n');
    expect(getYaml).toHaveBeenCalledTimes(2);
  });
});

it('stages the Soulseek profile, validates before saving and restores a saved profile after reopen', async () => {
  vi.clearAllMocks();
  const yaml = 'feature:\n  Pods: true\nweb:\n  port: 5030\n';
  getYaml.mockResolvedValue({ version: '"v1"', yaml });
  getYamlLocation.mockResolvedValue('config.yml');
  validateYaml.mockResolvedValue('');
  updateYaml.mockResolvedValue({});
  const onClose = vi.fn();
  const modal = render(<EditModal onClose={onClose} open theme="dark" />);
  fireEvent.click(await screen.findByRole('button', { name: 'Soulseek network profile' }));
  const staged = screen.getByLabelText('Options YAML').value;
  expect(staged).toContain('Pods: false');
  expect(validateYaml).toHaveBeenCalledWith({ yaml: staged });
  expect(updateYaml).not.toHaveBeenCalled();
  fireEvent.click(screen.getByRole('button', { name: 'Save' }));
  await waitFor(() => expect(onClose).toHaveBeenCalledOnce());
  expect(updateYaml).toHaveBeenCalledWith({ yaml: staged, version: '"v1"' });
  modal.unmount();
  getYaml.mockResolvedValue({ version: '"v2"', yaml: staged });
  render(<EditModal onClose={onClose} open theme="dark" />);
  fireEvent.click(await screen.findByRole('button', { name: 'Restore network settings' }));
  expect(screen.getByLabelText('Options YAML').value).toEqual(yaml);
  expect(updateYaml).toHaveBeenCalledTimes(1);
});

it('leaves unsupported YAML intact and does not send it to the server', async () => {
  vi.clearAllMocks();
  const yaml = 'feature: false';
  getYaml.mockResolvedValue({ version: '"v1"', yaml });
  render(<EditModal onClose={vi.fn()} open theme="dark" />);
  fireEvent.click(await screen.findByRole('button', { name: 'Soulseek network profile' }));
  expect(await screen.findByRole('alert')).toHaveTextContent('Check the network settings in YAML.');
  expect(screen.getByLabelText('Options YAML').value).toBe(yaml);
  expect(updateYaml).not.toHaveBeenCalled();
  expect(validateYaml).not.toHaveBeenCalled();
});
