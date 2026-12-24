import { useCallback, useEffect, useState } from 'react';
import { Box, Button, Chip, Paper, Table, TableBody, TableCell, TableHead, TableRow, Typography } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { useAuth } from '../../hooks/useAuth';
import { getErrorMessage } from '../../utils';
import { userApi } from './userApi';
import UserFormDialog from './UserFormDialog';
import { useConfirmedAction } from '../../hooks/useConfirmedAction';
const ROLE_LABELS = { OrgAdmin: 'Org Admin', Officer: 'Procurement Officer' };

export default function UsersPage() {
    const { user: me } = useAuth();
    const [users, setUsers] = useState([]);
    const [dialog, setDialog] = useState(null);   // { mode: 'create' } or { mode: 'reset', user }
    const [error, setError] = useState('');

    const load = useCallback(
        () => userApi.list().then(setUsers).catch((err) => setError(getErrorMessage(err))), []);
    useEffect(() => { load(); }, [load]);

    const act = useConfirmedAction(load, setError);
    const toggleActive = async (u) => {
        await act({
            title: u.isActive ? 'Deactivate user?' : 'Activate user?',
            message: u.isActive
                ? `${u.name} will no longer be able to log in.`
                : `${u.name} will be able to log in again.`,
            confirmText: u.isActive ? 'Deactivate' : 'Activate',
            danger: u.isActive,
            run: () => userApi.setActive(u.id, !u.isActive),
            successMessage: u.isActive
                ? 'User deactivated successfully.'
                : 'User activated successfully.',
        });
    };

    const handleSaved = () => { setDialog(null); load(); };

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <Typography variant="h5" sx={{ flexGrow: 1 }}>Users</Typography>
                <Button variant="contained" onClick={() => setDialog({ mode: 'create' })}>Add user</Button>
            </Box>

            {error && <MessageAlert message={error} severity="error" onClose={() => setError('')} sx={{ mb: 2 }} />}

            <Table size="small">
                <TableHead>
                    <TableRow>
                        <TableCell>Username</TableCell><TableCell>Role</TableCell>
                        <TableCell>Status</TableCell><TableCell align="right">Actions</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {users.map((u) => {
                        const isMe = u.username === me.username;
                        return (
                            <TableRow key={u.id} hover>
                                <TableCell>{u.username}{isMe && ' (you)'}</TableCell>
                                <TableCell>{ROLE_LABELS[u.role] ?? u.role}</TableCell>
                                <TableCell>
                                    <Chip size="small" label={u.isActive ? 'Active' : 'Inactive'} color={u.isActive ? 'success' : 'default'} />
                                </TableCell>
                                <TableCell align="right">
                                    <Button size="small" onClick={() => setDialog({ mode: 'reset', user: u })}>Reset password</Button>
                                    <Button size="small" disabled={isMe} color={u.isActive ? 'error' : 'primary'} onClick={() => toggleActive(u)}>
                                        {u.isActive ? 'Deactivate' : 'Activate'}
                                    </Button>
                                </TableCell>
                            </TableRow>
                        );
                    })}
                </TableBody>
            </Table>

            {dialog && <UserFormDialog mode={dialog.mode} user={dialog.user} onClose={() => setDialog(null)} onSaved={handleSaved} />}
        </Paper>
    );
}