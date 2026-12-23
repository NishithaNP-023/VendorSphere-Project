import { useEffect, useState } from 'react';
import { Alert, Paper, Typography } from '@mui/material';
import api from './api';
import { useAuth } from './hooks/useAuth';

export default function Dashboard() {
    const { user } = useAuth();
    const [me, setMe] = useState(null);
    const [error, setError] = useState('');

    useEffect(() => {
        api.get('/auth/me').then((r) => setMe(r.data)).catch(() => setError('Could not load profile.'));
    }, []);

    return (
        <Paper sx={{ p: 3 }}>
            <Typography variant="h5">Welcome, {user.username}</Typography>
            <Typography color="text.secondary" sx={{ mb: 2 }}>
                Dashboard cards will appear here later.
            </Typography>
            {error && <Alert severity="error">{error}</Alert>}
            {me && <pre>{JSON.stringify(me, null, 2)}</pre>}
        </Paper>
    );
}