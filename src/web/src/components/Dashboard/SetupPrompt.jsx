import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { Button, Icon, Segment } from 'semantic-ui-react';
import { getLocalStorageItem, setLocalStorageItem } from '../../lib/storage';
import LocalizedText from '../Shared/LocalizedText';
import SetupHealthCheckModal from '../System/Info/SetupHealthCheckModal';

const dismissedKey = 'slskdn:setup-prompt-dismissed:v1';

const SetupPrompt = ({ options, state }) => {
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
    </Segment>
  );
};

export default SetupPrompt;
