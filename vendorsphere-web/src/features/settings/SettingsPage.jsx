import { useEffect, useState } from 'react';
import { Box, Button, Paper, TextField, Typography } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { getErrorMessage } from '../../utils';
import { settingsApi } from '../evaluation/evaluationApi';

const WEIGHTS = [
    ['deliveryWeight', 'Delivery weight (%)'],
    ['qualityWeight', 'Quality weight (%)'],
    ['pricingWeight', 'Pricing weight (%)'],
];

export default function SettingsPage() {
    const [form, setForm] = useState(null);
    const [error, setError] = useState('');
    const [saved, setSaved] = useState(false);
    const [busy, setBusy] = useState(false);

    useEffect(() => {
        settingsApi.get().then(setForm).catch((err) => setError(getErrorMessage(err)));
    }, []);

    if (!form) return error ? <MessageAlert message={error} severity="error" onClose={() => setError('')} /> : <Typography>Loading...</Typography>;

    const total = form.deliveryWeight + form.qualityWeight + form.pricingWeight;
    const setField = (key) => (e) => {
        setSaved(false);
        setForm((f) => ({ ...f, [key]: Number(e.target.value) }));
    };

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        setBusy(true);
        try {
            setForm(await settingsApi.update(form));
            setSaved(true);
        } catch (err) {
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    return (
        <Paper sx={{ p: 3, maxWidth: 480 }}>
            <Typography variant="h5" sx={{ mb: 2 }}>Scoring settings</Typography>
            <form onSubmit={submit}>
                <MessageAlert message={error} severity="error" onClose={() => setError('')} sx={{ mb: 2 }} />
                <MessageAlert message={saved ? 'Settings saved. Run an evaluation to use them.' : ''} severity="success" onClose={() => setSaved(false)} sx={{ mb: 2 }} />

                {WEIGHTS.map(([key, label]) => (
                    <TextField key={key} type="number" label={label} fullWidth margin="dense" value={form[key]}
                        onChange={setField(key)} slotProps={{ htmlInput: { min: 0, max: 100 } }} />
                ))}
                <Typography color={total === 100 ? 'text.secondary' : 'error'} sx={{ my: 1 }}>
                    Total: {total}% (must be 100)
                </Typography>
                <TextField type="number" label="Minimum completed orders to be rated" fullWidth margin="dense"
                    value={form.minCompletedOrders} onChange={setField('minCompletedOrders')}
                    slotProps={{ htmlInput: { min: 1, max: 50 } }} />

                <Box sx={{ mt: 2, textAlign: 'right' }}>
                    <Button type="submit" variant="contained" disabled={busy || total !== 100}>
                        {busy ? 'Saving...' : 'Save'}
                    </Button>
                </Box>
            </form>
        </Paper>
    );
}