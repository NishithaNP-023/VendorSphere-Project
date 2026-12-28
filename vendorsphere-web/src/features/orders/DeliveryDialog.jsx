import { useState } from 'react';
import { Box, Button, Dialog, DialogActions, DialogContent, DialogTitle, MenuItem, TextField, Typography } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { getErrorMessage, toISODate } from '../../utils';
import { orderApi } from './orderApi';

export default function DeliveryDialog({ order, onClose, onSaved }) {
    const openLines = order.lines.filter((l) => l.pending > 0);

    const [lineId, setLineId] = useState(openLines[0]?.id ?? '');
    const [date, setDate] = useState(toISODate(new Date()));
    const [received, setReceived] = useState('');
    const [inspected, setInspected] = useState(null);   // null means "same as received"
    const [rejected, setRejected] = useState(0);
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);

    const line = order.lines.find((l) => l.id === lineId);
    const inspectedValue = inspected ?? received;
    const accepted = (Number(received) || 0) - (Number(rejected) || 0);

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        setBusy(true);
        try {
            const updated = await orderApi.recordDelivery(order.id, {
                lineId,
                deliveryDate: date,
                receivedQty: Number(received),
                inspectedQty: Number(inspectedValue),
                rejectedQty: Number(rejected),
            });
            onSaved(updated);
        } catch (err) {
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    return (
        <Dialog open onClose={onClose} fullWidth maxWidth="sm">
            <form onSubmit={submit}>
                <DialogTitle>Record delivery for {order.poNumber}</DialogTitle>
                <DialogContent>
                    <MessageAlert message={error} severity="error" onClose={() => setError('')} />

                    <TextField select required fullWidth margin="dense" label="Item" value={lineId}
                        onChange={(e) => setLineId(e.target.value)}>
                        {openLines.map((l) => (
                            <MenuItem key={l.id} value={l.id}>{l.productName} (pending {l.pending})</MenuItem>
                        ))}
                    </TextField>

                    <TextField required fullWidth margin="dense" type="date" label="Delivery date" value={date}
                        onChange={(e) => setDate(e.target.value)}
                        slotProps={{ inputLabel: { shrink: true }, htmlInput: { min: order.orderDate, max: toISODate(new Date()) } }} />

                    <Box sx={{ display: 'flex', gap: 1 }}>
                        <TextField required type="number" margin="dense" label="Received" value={received}
                            onChange={(e) => setReceived(e.target.value)} slotProps={{ htmlInput: { min: 1 } }} />
                        <TextField required type="number" margin="dense" label="Inspected" value={inspectedValue}
                            onChange={(e) => setInspected(e.target.value)} slotProps={{ htmlInput: { min: 0 } }} />
                        <TextField required type="number" margin="dense" label="Rejected" value={rejected}
                            onChange={(e) => setRejected(e.target.value)} slotProps={{ htmlInput: { min: 0 } }} />
                    </Box>

                    {line && (
                        <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
                            Accepted from this delivery: {accepted} &nbsp;|&nbsp; Still pending after this: {line.pending - accepted}
                        </Typography>
                    )}
                </DialogContent>
                <DialogActions>
                    <Button onClick={onClose}>Cancel</Button>
                    <Button type="submit" variant="contained" disabled={busy}>{busy ? 'Saving...' : 'Save delivery'}</Button>
                </DialogActions>
            </form>
        </Dialog>
    );
}