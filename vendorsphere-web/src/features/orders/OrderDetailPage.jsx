import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Box, Button, Paper, Table, TableBody, TableCell, TableHead, TableRow, Typography } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { useAuth } from '../../hooks/useAuth';
import { formatDate, formatMoney, getErrorMessage } from '../../utils';
import { orderApi } from './orderApi';
import StatusChip from './StatusChip';
import DeliveryDialog from './DeliveryDialog';
import { useConfirm } from '../../ConfirmContext';
export default function OrderDetailPage() {
    const { id } = useParams();
    const { user } = useAuth();
    const isOfficer = user.role === 'Officer';
    const [order, setOrder] = useState(null);
    const [error, setError] = useState('');
    const [showDelivery, setShowDelivery] = useState(false);
    const [notice, setNotice] = useState(null);   // { severity, text }
    const load = useCallback(
        () => orderApi.get(id).then(setOrder).catch((err) => setError(getErrorMessage(err))), [id]);
    useEffect(() => { load(); }, [load]);

    const confirm = useConfirm();
    const cancel = async () => {
        const ok = await confirm({
            title: 'Cancel this order?',
            message: `${order.poNumber} will be marked as cancelled. This cannot be undone.`,
            confirmText: 'Cancel order',
            cancelText: 'Keep order',
            danger: true,
        });
        if (!ok) return;
        try {
            setError('');
            setOrder(await orderApi.cancel(id));
        } catch (err) {
            setError(getErrorMessage(err));
        }
    };

    const handleDelivered = (updated) => {
        setOrder(updated);
        setShowDelivery(false);
        const pending = updated.lines.reduce((sum, l) => sum + l.pending, 0);
        setNotice(updated.status === 'Completed'
            ? { severity: 'success', text: 'Order fully delivered.' }
            : { severity: 'warning', text: `Partial delivery: ${pending} item(s) still pending.` });
    };

    const closeError = useCallback(() => setError(''), []);
    const closeNotice = useCallback(() => setNotice(null), []);

    if (!order) {
        return error ? <MessageAlert message={error} severity="error" onClose={closeError} /> : <Typography>Loading...</Typography>;
    }

    const canCancel = isOfficer && order.status === 'Pending' && order.deliveries.length === 0;

    const canRecord = isOfficer && (order.status === 'Pending' || order.status === 'PartiallyDelivered');

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2 }}>
                <Typography variant="h5">{order.poNumber}</Typography>
                <StatusChip status={order.status} isOverdue={order.isOverdue} />
                <Box sx={{ flexGrow: 1 }} />
                {canRecord && <Button variant="contained" onClick={() => setShowDelivery(true)}>Record delivery</Button>}
                {canCancel && <Button color="error" onClick={cancel}>Cancel order</Button>}
                <Button component={Link} to="/orders">Back to orders</Button>
            </Box>

            {notice && <MessageAlert message={notice.text} severity={notice.severity} onClose={closeNotice} />}

            {error && <MessageAlert message={error} severity="error" onClose={closeError} />}

            <Box sx={{ display: 'flex', gap: 6, mb: 3, flexWrap: 'wrap' }}>
                <div><Typography variant="caption">Vendor</Typography><Typography>{order.vendorName}</Typography></div>
                <div><Typography variant="caption">Order date</Typography><Typography>{formatDate(order.orderDate)}</Typography></div>
                <div><Typography variant="caption">Expected delivery</Typography><Typography>{formatDate(order.expectedDate)}</Typography></div>
                <div><Typography variant="caption">Total</Typography><Typography>{formatMoney(order.total)}</Typography></div>
            </Box>

            <Typography variant="subtitle1">Items</Typography>
            <Table size="small" sx={{ mb: 3 }}>
                <TableHead>
                    <TableRow>
                        <TableCell>Product</TableCell>
                        <TableCell align="right">Ordered</TableCell><TableCell align="right">Unit price</TableCell>
                        <TableCell align="right">Line total</TableCell><TableCell align="right">Received</TableCell>
                        <TableCell align="right">Rejected</TableCell><TableCell align="right">Accepted</TableCell>
                        <TableCell align="right">Pending</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {order.lines.map((l) => (
                        <TableRow key={l.id}>
                            <TableCell>{l.productName}</TableCell>
                            <TableCell align="right">{l.quantity}</TableCell>
                            <TableCell align="right">{formatMoney(l.unitPrice)}</TableCell>
                            <TableCell align="right">{formatMoney(l.lineTotal)}</TableCell>
                            <TableCell align="right">{l.received}</TableCell>
                            <TableCell align="right">{l.rejected}</TableCell>
                            <TableCell align="right">{l.accepted}</TableCell>
                            <TableCell align="right"><b>{l.pending}</b></TableCell>
                        </TableRow>
                    ))}
                </TableBody>
            </Table>

            <Typography variant="subtitle1">Delivery history</Typography>
            <Table size="small">
                <TableHead>
                    <TableRow>
                        <TableCell>Date</TableCell><TableCell>Product</TableCell>
                        <TableCell align="right">Received</TableCell><TableCell align="right">Inspected</TableCell>
                        <TableCell align="right">Rejected</TableCell><TableCell align="right">Accepted</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {order.deliveries.map((d) => (
                        <TableRow key={d.id}>
                            <TableCell>{formatDate(d.deliveryDate)}</TableCell>
                            <TableCell>{d.productName}</TableCell>
                            <TableCell align="right">{d.receivedQty}</TableCell>
                            <TableCell align="right">{d.inspectedQty}</TableCell>
                            <TableCell align="right">{d.rejectedQty}</TableCell>
                            <TableCell align="right">{d.acceptedQty}</TableCell>
                        </TableRow>
                    ))}
                    {order.deliveries.length === 0 && (
                        <TableRow><TableCell colSpan={6} align="center">No deliveries recorded yet.</TableCell></TableRow>
                    )}
                </TableBody>
            </Table>
            {showDelivery && <DeliveryDialog order={order} onClose={() => setShowDelivery(false)} onSaved={handleDelivered} />}
        </Paper>
    );
}