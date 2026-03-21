import { useEffect, useState } from "react";
import type { Feature } from "../types/feature";
import { fetchFeatures } from "../services/api";

/**
 * Hook that loads features from the API.
 */
export function useFeatures() {
  const [features, setFeatures] = useState<Feature[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    fetchFeatures()
      .then((data) => {
        if (!cancelled) setFeatures(data);
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setIsLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, []);

  return { features, isLoading, error };
}
