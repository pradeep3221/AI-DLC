import { useFeatures } from "../hooks/useFeatures";

export function HomePage() {
  const { features, isLoading, error } = useFeatures();

  return (
    <main style={{ maxWidth: 640, margin: "0 auto", padding: "2rem" }}>
      <h1>AI-DLC React Starter</h1>
      <p>Greenfield React + Vite + TypeScript scaffold.</p>

      <h2>Features</h2>
      {isLoading && <p>Loading…</p>}
      {error && <p style={{ color: "red" }}>{error}</p>}
      {!isLoading && !error && (
        <ul>
          {features.map((f) => (
            <li key={f.id}>
              <strong>{f.name}</strong> — {f.description}
            </li>
          ))}
        </ul>
      )}
    </main>
  );
}
