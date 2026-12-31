import LocalizedText from "../../Shared/LocalizedText";
import MetadataSettingsPanel from './MetadataSettingsPanel';
import MetadataProcessingPanel from './MetadataProcessingPanel';
import FtpIntegrationPanel from './FtpIntegrationPanel';
import SourceFeedIntegrationsPanel from './SourceFeedIntegrationsPanel';
import VpnPanel from './VpnPanel';
import MediaServerPanel from './MediaServerPanel';
import NotificationIntegrationsPanel from './NotificationIntegrationsPanel';
import LidarrPanel from './LidarrPanel';
import ServarrReadinessPanel from './ServarrReadinessPanel';
import FederationDiagnosticsPanel from './FederationDiagnosticsPanel';
import React from 'react';
import { Header, Icon, Segment } from 'semantic-ui-react';
import { providerOptions } from './providerOptions';

const Integrations = ({ options = {}, state = {} }) => {
  const providers = providerOptions(options);
  const lidarr = providers.get('lidarr');
  const lidarrEnabled = (lidarr.enabled ?? lidarr.Enabled) === true;

  return (
    <div className="integrations-admin">
      <Segment>
        <Header as="h3">
          <Icon name="plug" />
          <LocalizedText source={"Integrations"} /></Header>
        <p>
          <LocalizedText source={"Operational status and admin actions for integrations that affect connection routing, downloads, and external media managers."} /></p>
      </Segment>
      {(providers.supports('vpn') || state?.vpn || state?.Vpn || state?.VPN) && (
        <VpnPanel options={options} state={state} />
      )}
      {lidarrEnabled && <LidarrPanel options={options} />}
      <MetadataSettingsPanel options={options} />
      <MetadataProcessingPanel />
      <NotificationIntegrationsPanel options={options} />
      <SourceFeedIntegrationsPanel options={options} />
      {providers.supports('ftp') && <FtpIntegrationPanel options={options} />}
      <ServarrReadinessPanel options={options} />
      <MediaServerPanel />
      <FederationDiagnosticsPanel />
    </div>
  );
};

export default Integrations;
