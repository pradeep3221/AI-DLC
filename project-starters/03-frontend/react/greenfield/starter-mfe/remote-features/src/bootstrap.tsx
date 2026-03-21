import React from 'react';
import { createRoot } from 'react-dom/client';
import FeaturesApp from './FeaturesApp';

// Standalone bootstrap — allows the remote MFE to run independently for dev/testing
const root = createRoot(document.getElementById('root')!);
root.render(
  <React.StrictMode>
    <FeaturesApp />
  </React.StrictMode>
);
