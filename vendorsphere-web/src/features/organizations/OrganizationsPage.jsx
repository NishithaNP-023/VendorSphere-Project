import { useCallback, useEffect, useState } from 'react';
import {
    Box, Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, Paper, Table, TableBody,
    TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import MessageAlert from '../../MessageAlert';
import api from '../../api';
import { formatDateTime, getErrorMessage } from '../../utils';
import { useConfirmedAction } from '../../hooks/useConfirmedAction';
import PasswordField from '../../PasswordField';
const orgApi = {
    list: () => api.get('/organizations').then((r) => r.data),
    create: (body) => api.post('/organizations', body).then((r) => r.data),
    setActive: (id, active) => api.patch(`/organizations/${id}/${active ? 'activate' : 'deactivate'}`),
};

function CreateDialog({ onClose, onSaved }) {
    const [form, setForm] = useState({ name: '', adminUsername: '', adminPassword: '' });
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);
    const setField = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        setBusy(true);
        try {
            await orgApi.create(form);
            onSaved();
        } catch (err) {
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    return (
        <Dialog open onClose={onClose} fullWidth maxWidth="xs">
            <form onSubmit={submit}>
                <DialogTitle>Add organization</DialogTitle>
                <DialogContent>
                    <MessageAlert message={error} severity="error" onClose={() => setError('')} />
                    <TextField label="Organization name" required fullWidth margin="dense" autoFocus
                        value={form.name} onChange={setField('name')} />
                    <TextField label="First admin username" required fullWidth margin="dense"
                        value={form.adminUsername} onChange={setField('adminUsername')} />
                    <PasswordField label="First admin password" required fullWidth margin="dense"
                        helperText="At least 8 characters, with a letter and a digit."
                        value={form.adminPassword} onChange={setField('adminPassword')} />
                </DialogContent>
                <DialogActions>
                    <Button onClick={onClose}>Cancel</Button>
                    <Button type="submit" variant="contained" disabled={busy}>{busy ? 'Saving...' : 'Create'}</Button>
                </DialogActions>
            </form>
        </Dialog>
    );
}

export default function OrganizationsPage() {
    const [orgs, setOrgs] = useState([]);
    const [showCreate, setShowCreate] = useState(false);
    const [error, setError] = useState('');

    const load = useCallback(
        () => orgApi.list().then(setOrgs).catch((err) => setError(getErrorMessage(err))), []);
    useEffect(() => { load(); }, [load]);

    const act = useConfirmedAction(load, setError);
    const toggleActive = async (organization) => {
        await act({
            title: organization.isActive ? 'Deactivate organization?' : 'Activate organization?',
            message: organization.isActive
                ? `Nobody in ${organization.name} will be able to log in until you activate it again.`
                : `Users of ${organization.name} will be able to log in again.`,
            confirmText: organization.isActive ? 'Deactivate' : 'Activate',
            danger: organization.isActive,
            run: () => orgApi.setActive(organization.id, !organization.isActive),
            successMessage: organization.isActive
                ? 'Organization deactivated successfully.'
                : 'Organization activated successfully.',
        });
    };

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <Typography variant="h5" sx={{ flexGrow: 1 }}>Organizations</Typography>
                <Button variant="contained" onClick={() => setShowCreate(true)}>Add organization</Button>
            </Box>

            <MessageAlert message={error} severity="error" onClose={() => setError('')} />

            <Table size="small">
                <TableHead>
                    <TableRow>
                        <TableCell>ID</TableCell><TableCell>Name</TableCell><TableCell>Created</TableCell>
                        <TableCell>Status</TableCell><TableCell align="right" />
                    </TableRow>
                </TableHead>
                <TableBody>
                    {orgs.map((o) => (
                        <TableRow key={o.id} hover>
                            <TableCell>{o.id}</TableCell>
                            <TableCell>{o.name}</TableCell>
                            <TableCell>{formatDateTime(o.createdAt)}</TableCell>
                            <TableCell>
                                <Chip size="small" label={o.isActive ? 'Active' : 'Inactive'} color={o.isActive ? 'success' : 'default'} />
                            </TableCell>
                            <TableCell align="right">
                                <Button size="small" color={o.isActive ? 'error' : 'primary'} onClick={() => toggleActive(o)}>
                                    {o.isActive ? 'Deactivate' : 'Activate'}
                                </Button>
                            </TableCell>
                        </TableRow>
                    ))}
                </TableBody>
            </Table>

            {showCreate && <CreateDialog onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); load(); }} />}
        </Paper>
    );
}