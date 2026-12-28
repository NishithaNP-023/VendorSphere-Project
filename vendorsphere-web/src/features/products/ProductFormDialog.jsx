import { useEffect, useState } from 'react';
import {
    Autocomplete, Box, Button, Dialog, DialogActions, DialogContent, DialogTitle, MenuItem, TextField, Typography,
} from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { getErrorMessage } from '../../utils';
import { vendorApi } from '../vendors/vendorApi';
import { productApi } from './productApi';

const blankOffer = { vendorId: '', price: '', leadTimeDays: '' };

export default function ProductFormDialog({ productId, categories, readOnly, onClose, onSaved }) {
    const isEdit = Boolean(productId);
    const [form, setForm] = useState({ name: '', description: '', category: '' });
    const [offers, setOffers] = useState([{ ...blankOffer }]);
    const [vendors, setVendors] = useState([]);
    const [loading, setLoading] = useState(isEdit);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');

    // Vendor options = active vendors, plus any vendor already linked to this product
    const addVendors = (list) =>
        setVendors((prev) => [...prev, ...list.filter((v) => !prev.some((p) => p.id === v.id))]);

    useEffect(() => {
        vendorApi.search({ isActive: true, pageSize: 100 })
            .then((r) => addVendors(r.items))
            .catch((err) => setError(getErrorMessage(err)));

        if (!isEdit) return;
        productApi.get(productId)
            .then((p) => {
                setForm({ name: p.name, description: p.description ?? '', category: p.category ?? '' });
                setOffers(p.offers.map((o) => ({ vendorId: o.vendorId, price: o.price, leadTimeDays: o.leadTimeDays })));
                addVendors(p.offers.map((o) => ({ id: o.vendorId, vendorCode: o.vendorCode, name: o.vendorName })));
            })
            .catch((err) => setError(getErrorMessage(err)))
            .finally(() => setLoading(false));
    }, [productId, isEdit]);

    const setField = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));
    const setOffer = (index, key) => (e) =>
        setOffers((list) => list.map((o, i) => (i === index ? { ...o, [key]: e.target.value } : o)));
    const addOffer = () => setOffers((list) => [...list, { ...blankOffer }]);
    const removeOffer = (index) => setOffers((list) => list.filter((_, i) => i !== index));

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        if (offers.some((o) => !o.vendorId)) {
            setError('Choose a vendor for every row.');
            return;
        }
        const body = {
            ...form,
            offers: offers.map((o) => ({
                vendorId: Number(o.vendorId), price: Number(o.price), leadTimeDays: Number(o.leadTimeDays),
            })),
        };
        setBusy(true);
        try {
            if (isEdit) await productApi.update(productId, body);
            else await productApi.create(body);
            onSaved();
        } catch (err) {
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    const title = readOnly ? 'Product details' : isEdit ? 'Edit product' : 'Add product';

    return (
        <Dialog open onClose={onClose} fullWidth maxWidth="md">
            <form onSubmit={submit}>
                <DialogTitle>{title}</DialogTitle>
                <DialogContent>
                    <MessageAlert message={error} severity="error" onClose={() => setError('')} />
                    {loading ? <Typography>Loading...</Typography> : (
                        <>
                            <TextField label="Name" value={form.name} onChange={setField('name')}
                                required fullWidth margin="dense" disabled={readOnly} autoFocus={!isEdit} />
                            <Autocomplete freeSolo disabled={readOnly} options={categories} inputValue={form.category}
                                onInputChange={(_, value) => setForm((f) => ({ ...f, category: value }))}
                                renderInput={(params) => <TextField {...params} label="Category" required margin="dense" fullWidth />} />
                            <TextField label="Description" value={form.description} onChange={setField('description')}
                                fullWidth margin="dense" multiline rows={2} disabled={readOnly} />

                            <Typography variant="subtitle1" sx={{ mt: 2 }}>Vendors, prices and lead times</Typography>
                            {offers.map((o, i) => (
                                <Box key={i} sx={{ display: 'flex', gap: 1, alignItems: 'center', mt: 1 }}>
                                    <TextField select label="Vendor" value={o.vendorId} onChange={setOffer(i, 'vendorId')}
                                        size="small" sx={{ flex: 2 }} disabled={readOnly}>
                                        {vendors.map((v) => (
                                            <MenuItem key={v.id} value={v.id}
                                                disabled={offers.some((x, j) => j !== i && x.vendorId === v.id)}>
                                                {v.vendorCode} - {v.name}
                                            </MenuItem>
                                        ))}
                                    </TextField>
                                    <TextField label="Price" type="number" required size="small" sx={{ flex: 1 }}
                                        value={o.price} onChange={setOffer(i, 'price')} disabled={readOnly}
                                        slotProps={{ htmlInput: { min: 0.01, step: 0.01 } }} />
                                    <TextField label="Lead time (days)" type="number" required size="small" sx={{ flex: 1 }}
                                        value={o.leadTimeDays} onChange={setOffer(i, 'leadTimeDays')} disabled={readOnly}
                                        slotProps={{ htmlInput: { min: 0, max: 365 } }} />
                                    {!readOnly && (
                                        <Button color="error" disabled={offers.length === 1} onClick={() => removeOffer(i)}>Remove</Button>
                                    )}
                                </Box>
                            ))}
                            {!readOnly && <Button sx={{ mt: 1 }} onClick={addOffer}>+ Add vendor</Button>}
                        </>
                    )}
                </DialogContent>
                <DialogActions>
                    <Button onClick={onClose}>{readOnly ? 'Close' : 'Cancel'}</Button>
                    {!readOnly && <Button type="submit" variant="contained" disabled={busy || loading}>
                        {busy ? 'Saving...' : 'Save'}
                    </Button>}
                </DialogActions>
            </form>
        </Dialog>
    );
}