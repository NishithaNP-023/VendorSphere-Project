import { useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, MenuItem, TextField } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { getErrorMessage } from '../../utils';
import { userApi } from './userApi';
import PasswordField from '../../PasswordField';
export default function UserFormDialog({ mode, user, onClose, onSaved }) {
    const isReset = mode === 'reset';
    const [form, setForm] = useState({ username: '', role: 'Officer', password: '' });
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);

    const setField = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));

    const submit = async (e) => {
        e.preventDefault();
        setError('');
        setBusy(true);
        try {
            if (isReset) await userApi.resetPassword(user.id, form.password);
            else await userApi.create(form);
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
                <DialogTitle>{isReset ? `Reset password for ${user.username}` : 'Add user'}</DialogTitle>
                <DialogContent>
                    <MessageAlert message={error} severity="error" onClose={() => setError('')} sx={{ mb: 1 }} />
                    {!isReset && (
                        <>
                            <TextField label="Username" required fullWidth margin="dense" autoFocus
                                value={form.username} onChange={setField('username')} />
                            <TextField select label="Role" fullWidth margin="dense" value={form.role} onChange={setField('role')}>
                                <MenuItem value="Officer">Procurement Officer</MenuItem>
                                <MenuItem value="OrgAdmin">Org Admin</MenuItem>
                            </TextField>
                        </>
                    )}
                    <PasswordField label={isReset ? 'New password' : 'Password'} required fullWidth margin="dense"
                        helperText="At least 8 characters, with a letter and a digit."
                        value={form.password} onChange={setField('password')} />
                </DialogContent>
                <DialogActions>
                    <Button onClick={onClose}>Cancel</Button>
                    <Button type="submit" variant="contained" disabled={busy}>{busy ? 'Saving...' : 'Save'}</Button>
                </DialogActions>
            </form>
        </Dialog>
    );
}