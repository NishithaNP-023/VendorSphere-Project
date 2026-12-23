import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Alert, Box, Button, Paper, TextField, Typography } from '@mui/material';
import { useAuth } from './hooks/useAuth';

export default function Login() {
    const { login } = useAuth();
    const navigate = useNavigate();
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        if (!username.trim() || !password) {
            setError('Enter your username and password.');
            return;
        }
        setBusy(true);
        try {
            await login(username.trim(), password);
            navigate('/');
        } catch (err) {
            setError(err.response?.data?.message ?? 'Cannot reach the server. Is the API running?');
        } finally {
            setBusy(false);
        }
    };

    return (
        <Box sx={{ minHeight: '100vh', display: 'grid', placeItems: 'center', bgcolor: '#f4f6f8' }}>
            <Paper sx={{ p: 4, width: 360 }} elevation={3}>
                <Typography variant="h5" fontWeight={600}>VendorSphere</Typography>
                <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
                    Vendor performance management
                </Typography>
                <form onSubmit={submit}>
                    {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
                    <TextField label="Username" fullWidth margin="normal" autoFocus
                        value={username} onChange={(e) => setUsername(e.target.value)} />
                    <TextField label="Password" type="password" fullWidth margin="normal"
                        value={password} onChange={(e) => setPassword(e.target.value)} />
                    <Button type="submit" variant="contained" fullWidth disabled={busy} sx={{ mt: 2 }}>
                        {busy ? 'Signing in...' : 'Sign in'}
                    </Button>
                </form>
            </Paper>
        </Box>
    );
}