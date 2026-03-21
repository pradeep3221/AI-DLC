import React, { Suspense, lazy } from 'react';
import { Routes, Route, Link } from 'react-router-dom';

// Lazy-load the remote micro frontend via Module Federation
const RemoteFeatures = lazy(() => import('features_mfe/FeaturesApp'));

const HomePage: React.FC = () => (
  <div>
    <h1>AI-DLC MFE Shell</h1>
    <p>
      This is the <strong>shell</strong> (host) application using Webpack 5
      Module Federation to compose micro frontends at runtime.
    </p>
    <ul>
      <li>Shell owns layout, routing, and authentication</li>
      <li>Remote MFEs are loaded dynamically at runtime</li>
      <li>Shared dependencies (React, React Router) are singletons</li>
    </ul>
    <p>
      <Link to="/features">View Remote Features MFE →</Link>
    </p>
  </div>
);

const App: React.FC = () => (
  <div>
    <header style={{ padding: '0 1.5rem', height: 56, display: 'flex', alignItems: 'center', justifyContent: 'space-between', background: '#1976d2', color: '#fff' }}>
      <strong>AI-DLC MFE Shell</strong>
      <nav>
        <Link to="/" style={{ color: '#fff', marginRight: '1rem' }}>Home</Link>
        <Link to="/features" style={{ color: '#fff' }}>Features (Remote)</Link>
      </nav>
    </header>
    <main style={{ padding: '2rem', maxWidth: 960, margin: '0 auto' }}>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route
          path="/features/*"
          element={
            <Suspense fallback={<p>Loading remote MFE…</p>}>
              <RemoteFeatures />
            </Suspense>
          }
        />
        <Route path="*" element={<h1>404 — Not Found</h1>} />
      </Routes>
    </main>
  </div>
);

export default App;
