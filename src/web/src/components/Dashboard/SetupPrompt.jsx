import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { Button, Icon, Segment } from 'semantic-ui-react';
import { getLocalStorageItem, setLocalStorageItem } from '../../lib/storage';
import LocalizedText from '../Shared/LocalizedText';
import SetupHealthCheckModal from '../System/Info/SetupHealthCheckModal';

const dismissedKey = 'slskdn:setup-prompt-dismissed:v1';

const SetupPrompt = ({ onDismiss, options, state }) => {
  const [dismissed, setDismissed] = useState(() => getLocalStorageItem(dismissedKey) === 'true');
  if (dismissed) return null;

  return (
    <Segment as="section" className="dashboard-setup" data-testid="dashboard-setup">
      <div className="dashboard-setup-actions">
        <SetupHealthCheckModal options={options} state={state} />
        <Link to="/system/options">
          <Icon name="key" />
          <LocalizedText source="Options" />
        </Link>
        <Link to="/system/network">
          <Icon name="globe" />
          <LocalizedText source="DHT" /> · <LocalizedText source="Visibility" />
        </Link>
        <Link to="/system/experience">
          <Icon name="compass" />
          <LocalizedText source="Navigation" />
        </Link>
        <Button
          basic
          onClick={() => {
            setLocalStorageItem(dismissedKey, 'true');
            onDismiss?.();
            setDismissed(true);
          }}
          type="button"
        >
          <LocalizedText source="Dismiss" />
        </Button>
      </div>
      <p>
        <LocalizedText source="Sharing is optional. Add a share root only when you want other peers to browse selected folders." />
      </p>
      <details>
        <summary><LocalizedText source="What others can see" /></summary>
        <ul>
          <li>
            <Link to="/system/policies#dht"><LocalizedText source="Public" /> DHT</Link>
            {' — '}<LocalizedText source="IP address and port" />
          </li>
          <li>
            <Link to="/system/options"><LocalizedText source="Mesh" /></Link>
            {' — '}<LocalizedText source="Server metadata" />
          </li>
          <li>
            <Link to="/system/options"><LocalizedText source="Pods" /></Link>
            {' — '}<LocalizedText source="Group membership" />
          </li>
          <li>
            <Link to="/system/options"><code dir="ltr">feature.SocialFederation</code></Link>
            {' — '}<LocalizedText source="Profile and activity" />
          </li>
          <li>
            <Link to="/system/options"><LocalizedText source="Multi-source downloads" /></Link>
            {' — '}<LocalizedText source="Requests for parts of a file" />
          </li>
          <li>
            <a
              href="https://github.com/snapetech-org/slskdN/blob/main/docs/integrations/snapetech-mcp.md#tools-and-api-access"
              rel="noreferrer"
              target="_blank"
            >
              <bdi>Model Context Protocol (MCP)</bdi> · <LocalizedText source="Bridge" />
            </a>
            {' — '}<LocalizedText source="An external assistant can read server status, downloads and transfer statistics." />
            {' '}<Link to="/system/policies#api-keys"><LocalizedText source="API Key" /></Link>
            {' · '}<a
              href="https://github.com/snapetech-org/slskdN/blob/main/docs/MCP-HARDENING.md"
              rel="noreferrer"
              target="_blank"
            >
              <bdi>Moderation / Control Plane</bdi> (<LocalizedText source="Security and Access" />)
            </a>
          </li>
        </ul>
        <a
          href="https://github.com/snapetech-org/slskdN/blob/main/docs/reference/glossary.md#what-other-people-can-see"
          rel="noreferrer"
          target="_blank"
        >
          <LocalizedText source="Network Configuration" />
        </a>
      </details>
    </Segment>
  );
};

export default SetupPrompt;
