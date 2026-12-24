import { useEffect, useMemo, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { Alert, Box, Button, MenuItem, Paper, TextField, Typography } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { addDays, formatMoney, getErrorMessage, toISODate } from '../../utils';
import { vendorApi } from '../vendors/vendorApi';
import { productApi } from '../products/productApi';
import { orderApi } from './orderApi';

const blankLine = { productId: '', quantity: '', unitPrice: '' };

export default function OrderCreatePage() {
    const navigate = useNavigate();
    const prefill = useLocation().state;
    const [vendors, setVendors] = useState([]);
    const [vendorId, setVendorId] = useState('');
    const [offers, setOffers] = useState([]);
    const [expectedDate, setExpectedDate] = useState(addDays(7));
    const [lines, setLines] = useState([{ ...blankLine }]);
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);

    useEffect(() => {
        vendorApi.search({ isActive: true, pageSize: 100 })
            .then((response) => setVendors(response.items))
            .catch((error) => setError(getErrorMessage(error)));
    }, []);

    useEffect(() => {
        if (!prefill) return;

        productApi.byVendor(prefill.vendorId).then((vendorOffers) => {
            setVendorId(prefill.vendorId);
            setExpectedDate(prefill.expectedDate);
            setOffers(vendorOffers);

            const offer = vendorOffers.find((offer) => offer.productId === prefill.productId);

            setLines([{
                productId: prefill.productId,
                quantity: prefill.quantity,
                unitPrice: offer?.price ?? ''
            }]);
        }).catch((error) => setError(getErrorMessage(error)));
    }, [prefill]);

    const chooseVendor = async (event) => {
        const selectedVendorId = event.target.value;
        setVendorId(selectedVendorId);
        setLines([{ ...blankLine }]);
        setOffers([]);
        try {
            setOffers(await productApi.byVendor(selectedVendorId));
        } catch (error) {
            setError(getErrorMessage(error));
        }
    };

    const setLine = (index, patch) =>
        setLines((currentLines) => currentLines.map((line, lineIndex) => (lineIndex === index ? { ...line, ...patch } : line)));

    const chooseProduct = (index) => (event) => {
        const offer = offers.find((offer) => offer.productId === event.target.value);
        setLine(index, { productId: event.target.value, unitPrice: offer?.price ?? '' });
    };

    const total = useMemo(
        () => lines.reduce((runningTotal, line) => runningTotal + (Number(line.quantity) || 0) * (Number(line.unitPrice) || 0), 0), [lines]);


    const submit = async (event) => {
        event.preventDefault();
        setError('');
        if (!vendorId) return setError('Choose a vendor.');
        if (lines.some((line) => !line.productId)) return setError('Choose a product for every row.');

        setBusy(true);
        try {
            const order = await orderApi.create({
                vendorId: Number(vendorId),
                expectedDate,
                lines: lines.map((line) => ({
                    productId: Number(line.productId), quantity: Number(line.quantity), unitPrice: Number(line.unitPrice),
                })),
            });
            navigate(`/orders/${order.id}`);
        } catch (error) {
            setError(getErrorMessage(error));
        } finally {
            setBusy(false);
        }
    };

    return (
        <Paper sx={{ p: 3 }}>
            <Typography variant="h5" sx={{ mb: 2 }}>New purchase order</Typography>
            <form onSubmit={submit}>
                <MessageAlert message={error} severity="error" onClose={() => setError('')} />

                <Box sx={{ display: 'flex', gap: 2, mb: 3, flexWrap: 'wrap' }}>
                    <TextField select required label="Vendor" value={vendorId} onChange={chooseVendor} sx={{ minWidth: 280 }}>
                        {vendors.map((vendor) => <MenuItem key={vendor.id} value={vendor.id}>{vendor.vendorCode} - {vendor.name}</MenuItem>)}
                    </TextField>
                    <TextField required type="date" label="Expected delivery" value={expectedDate}
                        onChange={(event) => setExpectedDate(event.target.value)}
                        slotProps={{ inputLabel: { shrink: true }, htmlInput: { min: toISODate(new Date()) } }} />
                </Box>

                <Typography variant="subtitle1">Items</Typography>
                {!vendorId && <Typography color="text.secondary">Choose a vendor to see the items it supplies.</Typography>}
                {vendorId && offers.length === 0 && (
                    <Alert severity="info" sx={{ my: 1 }}>This vendor has no active products yet. Ask your admin to link some.</Alert>
                )}

                {vendorId && offers.length > 0 && lines.map((line, lineIndex) => {
                    const offer = offers.find((offer) => offer.productId === line.productId);
                    return (
                        <Box key={lineIndex} sx={{ display: 'flex', gap: 1, alignItems: 'flex-start', mt: 1 }}>
                            <TextField select required label="Product" size="small" sx={{ flex: 3 }}
                                value={line.productId} onChange={chooseProduct(lineIndex)}
                                helperText={offer ? `Vendor lead time: ${offer.leadTimeDays} days` : ' '}>
                                {offers.map((offer) => (
                                    <MenuItem key={offer.productId} value={offer.productId}
                                        disabled={lines.some((existingLine, existingLineIndex) => existingLineIndex !== lineIndex && existingLine.productId === offer.productId)}>
                                        {offer.productName}
                                    </MenuItem>
                                ))}
                            </TextField>
                            <TextField required type="number" label="Quantity" size="small" sx={{ flex: 1 }}
                                value={line.quantity} onChange={(e) => setLine(lineIndex, { quantity: e.target.value })}
                                slotProps={{ htmlInput: { min: 1, step: 1 } }} />
                            <TextField required type="number" label="Unit price" size="small" sx={{ flex: 1 }}
                                value={line.unitPrice} onChange={(e) => setLine(lineIndex, { unitPrice: e.target.value })}
                                slotProps={{ htmlInput: { min: 0.01, step: 0.01 } }} />
                            <Typography sx={{ flex: 1, pt: 1, textAlign: 'right' }}>
                                {formatMoney((Number(line.quantity) || 0) * (Number(line.unitPrice) || 0))}
                            </Typography>
                            <Button color="error" disabled={lines.length === 1}
                                onClick={() => setLines((currentLines) =>currentLines.filter((_, currentIndex) => currentIndex !== lineIndex))}>Remove</Button>
                        </Box>
                    );
                })}

                {vendorId && offers.length > 0 && (
                    <Button sx={{ mt: 1 }} onClick={() => setLines((currentLines) => [...currentLines, { ...blankLine }])}>+ Add item</Button>
                )}

                <Typography variant="h6" sx={{ mt: 3, textAlign: 'right' }}>Total: {formatMoney(total)}</Typography>

                <Box sx={{ display: 'flex', gap: 2, justifyContent: 'flex-end', mt: 2 }}>
                    <Button component={Link} to="/orders">Cancel</Button>
                    <Button type="submit" variant="contained" disabled={busy}>{busy ? 'Saving...' : 'Create order'}</Button>
                </Box>
            </form>
        </Paper>
    );
}