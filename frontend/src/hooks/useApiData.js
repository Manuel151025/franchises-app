import { useEffect, useState } from 'react';

/**
 * Loads data from the API and exposes loading / error state.
 * `loadFn` must be memoized with useCallback so it only changes when its inputs change.
 */
export function useApiData(loadFn) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    // Ignores the response if the component unmounted or the inputs changed meanwhile.
    let ignore = false;

    setLoading(true);
    setError('');

    loadFn()
      .then((result) => {
        if (!ignore) setData(result);
      })
      .catch((err) => {
        if (!ignore) setError(err.message);
      })
      .finally(() => {
        if (!ignore) setLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, [loadFn, reloadKey]);

  const reload = () => setReloadKey((key) => key + 1);

  return { data, setData, loading, error, reload };
}
