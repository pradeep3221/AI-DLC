import type { Feature } from "../types/feature";

const API_BASE = import.meta.env.VITE_API_URL ?? "";

/**
 * Fetch all features from the backend.
 */
export async function fetchFeatures(): Promise<Feature[]> {
  const res = await fetch(`${API_BASE}/api/v1/features`);
  if (!res.ok) throw new Error(`API error: ${res.status}`);
  return res.json();
}
