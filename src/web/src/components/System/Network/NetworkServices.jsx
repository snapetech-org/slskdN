import { swarmActivity } from '../../../lib/swarmActivity';
import { urlBase } from '../../../config';
import { useRegionalLocale } from '../../../lib/regionalFormat';
import LocalizedText from '../../Shared/LocalizedText';
import React, { useState } from 'react';

// Permission to use an API is not evidence of traffic. Only use observed
// activity, and leave a missing observation unknown even for an enabled gate.
const flag = (value) => typeof value === 'boolean'
  ? <LocalizedText source={value ? 'On' : 'Off'} />
  : <LocalizedText source="Unknown" />;

const lastSeen = (value, locale) => {
  const time = Date.parse(value);
  if (!Number.isFinite(time) || time <= 0) return <LocalizedText source="Unknown" />;
  return (
    <time dateTime={new Date(time).toISOString()}>
      {new Date(time).toLocaleString(locale)}
    </time>
  );
};

const observation = (value) => (
  typeof value?.at === 'string' && Date.parse(value.at) > 0
    ? [value.recent, value.at, value.sent === true]
    : []
);

const NetworkServices = ({ gates, options, state, stats }) => {
  const [expanded, setExpanded] = useState(false);
  const locale = useRegionalLocale();
  const feature = options.feature ?? {};
  const dht = options.dht ?? options.dhtRendezvous;
  const meshCount = stats?.dht?.activeMeshConnections;
  const activity = stats?.activity;
  const policy = stats?.meshPolicy;
  const rows = [
    ['dht.enabled', state.pendingDhtPolicy?.enabled ?? dht?.enabled ?? gates.dht?.enabled,
      stats?.dht?.isDhtRunning, stats?.dht?.lastSuccessfulDhtContactAt],
    ['feature.Mesh', feature.mesh ?? gates.mesh?.enabled,
      Number.isFinite(meshCount) ? meshCount > 0 : undefined, stats?.mesh?.lastSyncTime],
    ['mesh.enable_stun', policy?.stun],
    ['mesh.enable_overlay × overlay.enable', policy?.overlay],
    ['overlay.enable_quic', policy?.quic],
    ['mesh.transport.enable_direct', policy?.direct],
    ['mesh.transport.tor.enabled', policy?.tor],
    ['mesh.transport.i2p.enabled', policy?.i2P],
    ['feature.MultiSourceDownloads', feature.multiSourceDownloads ?? gates.multiSourceDownloads?.enabled,
      swarmActivity(stats?.swarmJobs).running, activity?.swarm?.at],
    ['feature.Pods', feature.pods ?? gates.pods?.enabled,
      ...observation(activity?.pods)],
    ['feature.SocialFederation', feature.socialFederation ?? gates.socialFederation?.enabled,
      ...observation(activity?.federation)],
    ['feature.VirtualSoulfind', feature.virtualSoulfind ?? gates.virtualSoulfind?.enabled,
      ...observation(activity?.virtualSoulfind)],
    ['lan_discovery.advertise', options.lanDiscovery?.advertise,
      stats?.lanAdvertisement?.active, stats?.lanAdvertisement?.lastSentAt, true],
    ['signalSystem.enabled', options.signalSystem?.enabled, ...observation(activity?.signals)],
  ];

  return (
    <details
      className="ui segment network-service-summary"
      onToggle={(event) => setExpanded(event.currentTarget.open)}
    >
      <summary><LocalizedText source="Network Configuration" /></summary>
      {expanded && (
        <>
          <p><LocalizedText source="Soulseek network profile" />{' · '}
            <a href={`${urlBase}/system/options`}><LocalizedText source="Edit Options" /></a>
          </p>
          <p>
            <LocalizedText source="QUIC runtime available" />{' · '}{flag(policy?.quicSupported)}
          </p>
          <div className="network-service-scroll" tabIndex={0}>
            <table className="ui compact unstackable table">
              <thead>
                <tr>
                  <th scope="col"><LocalizedText source="Network" /></th>
                  <th scope="col"><LocalizedText source="Configured" /></th>
                  <th scope="col"><LocalizedText source="Active" /></th>
                  <th scope="col"><LocalizedText source="Last contact" /></th>
                  <th scope="col"><LocalizedText source="Disable" /></th>
                </tr>
              </thead>
              <tbody>
                {rows.map(([key, configured, active, contact, sent]) => (
                  <tr key={key}>
                    <th scope="row"><code dir="ltr">{key}</code></th>
                    <td>{flag(configured)}</td>
                    <td>{flag(active)}</td>
                    <td>
                      {sent && Date.parse(contact) > 0 && (
                        <><LocalizedText source="sent" />{' '}</>
                      )}
                      {lastSeen(contact, locale)}
                    </td>
                    <td>
                      <a href={urlBase + (key === 'dht.enabled' ? '/system/policies#dht' : '/system/options')}>
                        <LocalizedText source={key === 'dht.enabled' ? 'Policies' : 'Options'} />
                      </a>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </details>
  );
};

export default NetworkServices;
