import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
    Alert, Box, Button, Chip, MenuItem, Paper, Table, TableBody, TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import { useAuth } from '../../hooks/useAuth';
import { addDays, formatDate, formatMoney, formatScore, getErrorMessage, toISODate } from '../../utils';
import { productApi } from '../products/productApi';
import ClassChip from '../evaluation/ClassChip';
import { recommendApi } from './recommendApi';

export default function RecommendPage() {
    const { user } = useAuth();
    const navigate = useNavigate();
    const canOrder = user.role === 'Officer';

    const [products, setProducts] = useState([]);
    const [priorities, setPriorities] = useState([]);
    const [form, setForm] = useState({ productId: '', quantity: '', needByDate: addDays(14), priority: 'Balanced' });
    const [result, setResult] = useState(null);
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);

    useEffect(() => {
        productApi.search({ isActive: true, pageSize: 100 }).then((r) => setProducts(r.items))
            .catch((err) => setError(getErrorMessage(err)));
        recommendApi.priorities().then(setPriorities).catch((err) => setError(getErrorMessage(err)));
    }, []);

    const setField = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        setBusy(true);
        try {
            setResult(await recommendApi.recommend({
                productId: Number(form.productId),
                quantity: Number(form.quantity),
                needByDate: form.needByDate,
                priority: form.priority,
            }));
        } catch (err) {
            setResult(null);
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    // Opens the order form with the chosen vendor, item, quantity and date already filled in
    const createOrder = (option) =>
        navigate('/orders/new', {
            state: { vendorId: option.vendorId, productId: result.productId, quantity: result.quantity, expectedDate: result.needByDate },
        });

    const priorityHelp = priorities.find((p) => p.name === form.priority)?.description ?? ' ';

    return (
        <Paper sx={{ p: 3 }}>
            <Typography variant="h5" sx={{ mb: 2 }}>Vendor recommendation</Typography>

            <form onSubmit={submit}>
                <Box sx={{ display: 'flex', gap: 2, flexWrap: 'wrap', alignItems: 'flex-start' }}>
                    <TextField select required label="Product" size="small" sx={{ minWidth: 240 }}
                        value={form.productId} onChange={setField('productId')}>
                        {products.map((p) => <MenuItem key={p.id} value={p.id}>{p.name}</MenuItem>)}
                    </TextField>
                    <TextField required type="number" label="Quantity" size="small" sx={{ width: 130 }}
                        value={form.quantity} onChange={setField('quantity')} slotProps={{ htmlInput: { min: 1 } }} />
                    <TextField required type="date" label="Need by" size="small" value={form.needByDate}
                        onChange={setField('needByDate')}
                        slotProps={{ inputLabel: { shrink: true }, htmlInput: { min: toISODate(new Date()) } }} />
                    <TextField select label="Priority" size="small" sx={{ minWidth: 180 }} value={form.priority}
                        onChange={setField('priority')} helperText={priorityHelp}>
                        {priorities.map((p) => <MenuItem key={p.name} value={p.name}>{p.name}</MenuItem>)}
                    </TextField>
                    <Button type="submit" variant="contained" disabled={busy}>{busy ? 'Working...' : 'Recommend'}</Button>
                </Box>
            </form>

            {error && <Alert severity="error" sx={{ mt: 2 }}>{error}</Alert>}

            {result && (
                <Box sx={{ mt: 3 }}>
                    <Typography variant="subtitle1" sx={{ mb: 1 }}>
                        {result.productName}, quantity {result.quantity}, needed by {formatDate(result.needByDate)}
                    </Typography>

                    {result.options.length === 0 && (
                        <Alert severity="info">No active vendor supplies this product. Ask your admin to link one.</Alert>
                    )}
                    {result.options.length > 0 && !result.options.some((o) => o.meetsDeadline) && (
                        <Alert severity="warning" sx={{ mb: 1 }}>
                            No vendor can deliver by the need-by date. The options are ordered as closely as possible.
                        </Alert>
                    )}

                    {result.options.length > 0 && (
                        <Table size="small">
                            <TableHead>
                                <TableRow>
                                    <TableCell>#</TableCell><TableCell>Vendor</TableCell><TableCell>Rating</TableCell>
                                    <TableCell align="right">Unit price</TableCell><TableCell align="right">Total</TableCell>
                                    <TableCell>Delivery</TableCell><TableCell>Why</TableCell>
                                    {canOrder && <TableCell />}
                                </TableRow>
                            </TableHead>
                            <TableBody>
                                {result.options.map((o) => (
                                    <TableRow key={o.vendorId} hover selected={o.rank === 1}>
                                        <TableCell>
                                            {o.rank}
                                            {o.rank === 1 && <Chip size="small" color="primary" label="Best" sx={{ ml: 1 }} />}
                                        </TableCell>
                                        <TableCell>{o.vendorCode} - {o.vendorName}</TableCell>
                                        <TableCell>
                                            <ClassChip value={o.class} />
                                            {o.overall != null && <Typography variant="caption" sx={{ ml: 1 }}>{formatScore(o.overall)}</Typography>}
                                        </TableCell>
                                        <TableCell align="right">{formatMoney(o.unitPrice)}</TableCell>
                                        <TableCell align="right">{formatMoney(o.total)}</TableCell>
                                        <TableCell>
                                            {o.leadTimeDays} days, {formatDate(o.arrivalDate)}{' '}
                                            <Chip size="small" label={o.meetsDeadline ? 'On time' : 'Too late'}
                                                color={o.meetsDeadline ? 'success' : 'error'} />
                                        </TableCell>
                                        <TableCell>
                                            <ul style={{ margin: 0, paddingLeft: 18 }}>
                                                {o.reasons.map((r) => <li key={r}><Typography variant="body2">{r}</Typography></li>)}
                                            </ul>
                                        </TableCell>
                                        {canOrder && (
                                            <TableCell align="right">
                                                <Button size="small" variant="outlined" onClick={() => createOrder(o)}>Create order</Button>
                                            </TableCell>
                                        )}
                                    </TableRow>
                                ))}
                            </TableBody>
                        </Table>
                    )}
                </Box>
            )}
        </Paper>
    );
}