import { soulseekStatus } from '../../lib/soulseekStatus';
import DiscoveryGraphAtlasPanel from './DiscoveryGraphAtlasPanel';
import React from 'react';

const DiscoveryGraphAtlasPage = ({ server }) => (
  <div className="view">
    <DiscoveryGraphAtlasPanel
      disabled={!soulseekStatus(server).ready}
      persistRoute
    />
  </div>
);

export default DiscoveryGraphAtlasPage;
