import React, { useEffect, useState } from 'react';

interface Feature {
  id: string;
  name: string;
  description: string;
}

const FeaturesApp: React.FC = () => {
  const [features, setFeatures] = useState<Feature[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    // TODO: Replace with real API endpoint
    const fetchFeatures = async () => {
      try {
        const res = await fetch('/api/v1/features');
        if (!res.ok) throw new Error(`HTTP ${res.status}`);
        setFeatures(await res.json());
      } catch (err) {
        setError('Could not load features.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchFeatures();
  }, []);

  return (
    <div>
      <h2>Features (Remote MFE)</h2>
      <p style={{ color: '#757575', fontSize: '0.9rem' }}>
        This component is loaded from a separate Webpack build via Module Federation.
      </p>

      {loading && <p>Loading…</p>}
      {error && <p style={{ color: '#d32f2f' }}>{error}</p>}
      {!loading && features.length === 0 && !error && <p>No features found.</p>}

      <ul style={{ listStyle: 'none', padding: 0 }}>
        {features.map((f) => (
          <li
            key={f.id}
            style={{
              padding: '0.75rem 1rem',
              border: '1px solid #e0e0e0',
              borderRadius: 4,
              marginBottom: '0.5rem',
              background: '#fff',
            }}
          >
            <strong>{f.name}</strong>
            <div>{f.description}</div>
          </li>
        ))}
      </ul>
    </div>
  );
};

export default FeaturesApp;
