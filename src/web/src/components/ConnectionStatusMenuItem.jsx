import { soulseekStatus } from '../lib/soulseekStatus';
import LocalizedText from "./Shared/LocalizedText";
import { interfaceText } from "../lib/interfaceLocale";
import * as relayAPI from '../lib/relay';
import { connect, disconnect } from '../lib/server';
import React from 'react';
import { Icon, Menu, Popup } from 'semantic-ui-react';

const ConnectionStatusMenuItem = ({
  connectionWatchdog,
  controller = {},
  mode,
  pendingReconnect,
  server,
  user,
}) => {
  if (mode === 'Agent') {
    const controllerState = ['Connected', 'Connecting', 'Reconnecting', 'Disconnected'].includes(controller?.state)
      ? interfaceText(controller.state)
      : controller?.state;
    const isConnected = controller?.state === 'Connected';
    const isTransitioning = ['Connecting', 'Reconnecting'].includes(
      controller?.state,
    );
    const description = isConnected
      ? 'Disconnect from the relay controller.'
      : 'Connect to the relay controller.';

    return (
      <Popup
        content={description}
        trigger={(
          <Menu.Item
            as="button"
          type="button"
          aria-label={description}
            onClick={() =>
              isConnected ? relayAPI.disconnect() : relayAPI.connect()
            }
            title={description}
          >
            <Icon.Group className="menu-icon-group">
              <Icon
                color={
                  controller?.state === 'Connected'
                    ? 'green'
                    : isTransitioning
                      ? 'yellow'
                      : 'grey'
                }
                name="plug"
              />
              {!isConnected && (
                <Icon
                  className="menu-icon-no-shadow"
                  color="red"
                  corner="bottom right"
                  name="close"
                />
              )}
            </Icon.Group>
            <LocalizedText source={"Controller"} />{" "}{controllerState}
          </Menu.Item>
        )}
      />
    );
  }

  const status = soulseekStatus(server, connectionWatchdog);
  const canAct = status.ready || status.phase === 'disconnected' || status.phase === 'retrying';
  const description = status.ready
    ? 'Disconnect from the Soulseek server.'
    : canAct ? 'Connect to the Soulseek server.' : interfaceText(status.label);

  return (
    <Popup
      content={description}
      trigger={(
        <Menu.Item
          as="button"
          type="button"
          aria-disabled={!canAct}
          aria-label={description}
          data-connection-phase={status.phase}
          className={canAct ? undefined : 'disabled'}
          onClick={canAct ? () => status.ready ? disconnect() : connect() : undefined}
          title={description}
        >
          <Icon.Group className="menu-icon-group">
            <Icon
              color={status.ready && pendingReconnect ? 'yellow' : status.color}
              name="plug"
            />
            {status.ready && user?.privileges?.isPrivileged && (
              <Icon className="menu-icon-no-shadow" color="yellow" corner name="star" />
            )}
            {!status.ready && (
              <Icon
                className="menu-icon-no-shadow"
                color={status.color}
                corner="bottom right"
                name={status.phase === 'disconnected' ? 'close' : 'clock'}
              />
            )}
          </Icon.Group>
          <span role="status"><LocalizedText source={status.label} /></span>
        </Menu.Item>
      )}
    />
  );
};

export default ConnectionStatusMenuItem;
