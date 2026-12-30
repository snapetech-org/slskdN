import React from 'react';
import { useLocation } from 'react-router-dom';
import { Button, Message } from 'semantic-ui-react';
import LocalizedText from './Shared/LocalizedText';

// A failed lazy import is cached by React. Reload only on request, keeping
// the URL and browser storage intact. Other routes can still be visited.
class PageBoundary extends React.Component {
  state = { failed: false, locationKey: this.props.locationKey };

  static getDerivedStateFromProps({ locationKey }, state) {
    return locationKey === state.locationKey ? null : { failed: false, locationKey };
  }

  static getDerivedStateFromError() {
    return { failed: true };
  }

  render() {
    if (!this.state.failed) return this.props.children;
    return (
      <div className="view" data-testid="route-recovery">
        <Message warning role="alert">
          <p>
            <LocalizedText source="This page could not load. Refresh or choose another page." />
          </p>
          <Button onClick={() => window.location.reload()} type="button">
            <LocalizedText source="Refresh" />
          </Button>
        </Message>
      </div>
    );
  }
}

const RouteRecovery = ({ children }) => {
  const location = useLocation();
  return <PageBoundary locationKey={location.key}>{children}</PageBoundary>;
};

export default RouteRecovery;
