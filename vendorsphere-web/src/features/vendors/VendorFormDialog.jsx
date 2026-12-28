import { useState } from 'react';
import { Autocomplete, Button, Dialog, DialogActions, DialogContent, DialogTitle, TextField } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { vendorApi } from './vendorApi';
import { getErrorMessage } from '../../utils';

const FIELDS = ['vendorCode', 'name', 'category', 'contactPerson', 'email', 'phone', 'address'];
const initial = (v) => Object.fromEntries(FIELDS.map((k) => [k, v?.[k] ?? '']));

export default function VendorFormDialog({ vendor, categories, onClose, onSaved }) {
    const isEdit = Boolean(vendor?.id);
    const [form, setForm] = useState(() => initial(vendor));
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);
    const phoneInvalid = !/^[6-9]\d{9}$/.test(form.phone);
    const setField = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));
    const text = (key, label, props = {}) => (
        <TextField label={label} value={form[key]} onChange={setField(key)} fullWidth margin="dense" {...props} />
    );

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        setBusy(true);
        try {
            const details = { ...form };
            if (isEdit) {
                delete details.vendorCode;
                await vendorApi.update(vendor.id, details);
            } else {
                await vendorApi.create(form);
            }
            onSaved();
        } catch (err) {
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    return (
        <Dialog open onClose={onClose} fullWidth maxWidth="sm">
            <form onSubmit={submit}>
                <DialogTitle>{isEdit ? 'Edit vendor' : 'Add vendor'}</DialogTitle>
                <DialogContent>
                    {error && <MessageAlert message={error} severity="error" onClose={() => setError('')} sx={{ mb: 1 }} />}
                    {text('vendorCode', 'Vendor code', { required: true, disabled: isEdit, autoFocus: !isEdit })}
                    {text('name', 'Name', { required: true })}
                    <Autocomplete
                        freeSolo
                        options={categories}
                        inputValue={form.category}
                        onInputChange={(_, value) => setForm((f) => ({ ...f, category: value }))}
                        renderInput={(params) => <TextField {...params} label="Category" required margin="dense" fullWidth />}
                    />
                    {text('contactPerson', 'Contact person', { required: true })}
                    {text('email', 'Email', { required: true, type: 'email' })}
                    {text('phone', 'Phone', {
                        required: true,
                        onChange: (e) => setForm((f) => ({
                            ...f,
                            phone: e.target.value.replace(/\D/g, '').slice(0, 10),
                        })),
                        error: form.phone !== '' && phoneInvalid,
                        helperText: form.phone !== '' && phoneInvalid
                            ? 'Enter 10 digits starting with 6, 7, 8 or 9.'
                            : '',
                        inputProps: { inputMode: 'numeric', maxLength: 10 },
                    })}
                    {text('address', 'Address', { multiline: true, rows: 2 })}
                </DialogContent>
                <DialogActions>
                    <Button onClick={onClose}>Cancel</Button>
                    <Button type="submit" variant="contained" disabled={busy || phoneInvalid}>{busy ? 'Saving...' : 'Save'}</Button>
                </DialogActions>
            </form>
        </Dialog>
    );
}