import { useCallback, useEffect, useState } from 'react';
import { getErrorMessage } from '../utils';

export function usePagedList(fetcher, params, pageSize = 10) {
    const [page, setPage] = useState(0);
    const [data, setData] = useState({ items: [], total: 0 });
    const [error, setError] = useState('');

    const load = useCallback(async () => {
        try {
            setError('');
            setData(await fetcher({ ...params, page: page + 1, pageSize }));
        } catch (err) {
            setError(getErrorMessage(err));
        }
    }, [fetcher, params, page, pageSize]);

    useEffect(() => {                       
        const timer = setTimeout(load, 300);
        return () => clearTimeout(timer);
    }, [load]);

    return { data, page, setPage, error, setError, reload: load };
}