import { useCallback, useEffect, useState } from 'react';
import {
    Box, Button, Chip, FormControl, InputLabel, MenuItem, Paper, Select, Table, TableBody,
    TableCell, TableContainer, TableHead, TablePagination, TableRow, TextField, Typography,
} from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { useAuth } from '../../hooks/useAuth';
import { getErrorMessage } from '../../utils';
import { vendorApi } from './vendorApi';
import VendorFormDialog from './VendorFormDialog';
import { useConfirmedAction } from '../../hooks/useConfirmedAction';
const PAGE_SIZE = 10;

export default function VendorsPage() {
    const { user } = useAuth();
    const isAdmin = user.role === 'OrgAdmin';

    const [filters, setFilters] = useState({ search: '', category: '', status: '' });
    const [page, setPage] = useState(0);
    const [data, setData] = useState({ items: [], total: 0 });
    const [categories, setCategories] = useState([]);
    const [editing, setEditing] = useState(null);   // null = closed, {} = new vendor, vendor = edit
    const [error, setError] = useState('');
    const [notice, setNotice] = useState({ message: '', severity: 'success' });
    const loadCategories = useCallback(
        () => vendorApi.categories().then(setCategories).catch(() => { }), []);

    const load = useCallback(async () => {
        try {
            setError('');
            setData(await vendorApi.search({
                search: filters.search || undefined,
                category: filters.category || undefined,
                isActive: filters.status === '' ? undefined : filters.status === 'active',
                page: page + 1,
                pageSize: PAGE_SIZE,
            }));
        } catch (err) {
            setError(getErrorMessage(err));
        }
    }, [filters, page]);

    useEffect(() => { loadCategories(); }, [loadCategories]);
    useEffect(() => {                       // small delay so typing doesn't call the API on every key
        const timer = setTimeout(load, 300);
        return () => clearTimeout(timer);
    }, [load]);

    const changeFilter = (key) => (e) => {
        setFilters((f) => ({ ...f, [key]: e.target.value }));
        setPage(0);
    };

    const act = useConfirmedAction(load, (message, severity) => setNotice({ message, severity }));
    const toggleActive = async (vendor) => {
        await act({
            title: vendor.isActive ? 'Deactivate vendor?' : 'Activate vendor?',
            message: vendor.isActive
                ? `${vendor.name} will no longer be available for new orders.`
                : `${vendor.name} will be available for new orders again.`,
            confirmText: vendor.isActive ? 'Deactivate' : 'Activate',
            danger: vendor.isActive,
            run: () => vendorApi.setActive(vendor.id, !vendor.isActive),
            successMessage: vendor.isActive
                ? 'Vendor deactivated successfully.'
                : 'Vendor activated successfully.',
        });
    };

    const handleSaved = () => { setEditing(null); load(); loadCategories(); };

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <Typography variant="h5" sx={{ flexGrow: 1 }}>Vendors</Typography>
                {isAdmin && <Button variant="contained" onClick={() => setEditing({})}>Add vendor</Button>}
            </Box>

            <Box sx={{ display: 'flex', gap: 2, mb: 2, flexWrap: 'wrap' }}>
                <TextField size="small" label="Search by ID, code or name" value={filters.search}
                    onChange={changeFilter('search')} sx={{ minWidth: 260 }} />
                <FormControl size="small" sx={{ minWidth: 160 }}>
                    <InputLabel>Category</InputLabel>
                    <Select label="Category" value={filters.category} onChange={changeFilter('category')}>
                        <MenuItem value="">All</MenuItem>
                        {categories.map((c) => <MenuItem key={c} value={c}>{c}</MenuItem>)}
                    </Select>
                </FormControl>
                <FormControl size="small" sx={{ minWidth: 140 }}>
                    <InputLabel>Status</InputLabel>
                    <Select label="Status" value={filters.status} onChange={changeFilter('status')}>
                        <MenuItem value="">All</MenuItem>
                        <MenuItem value="active">Active</MenuItem>
                        <MenuItem value="inactive">Inactive</MenuItem>
                    </Select>
                </FormControl>
            </Box>

            {error && <MessageAlert message={error} severity="error" onClose={() => setError('')} sx={{ mb: 2 }} />}
            <MessageAlert message={notice.message} severity={notice.severity} onClose={() => setNotice({ message: '', severity: 'success' })} sx={{ mb: 2 }} />

            <TableContainer>
                <Table size="small">
                    <TableHead>
                        <TableRow>
                            <TableCell>ID</TableCell><TableCell>Code</TableCell><TableCell>Name</TableCell>
                            <TableCell>Category</TableCell><TableCell>Contact</TableCell><TableCell>Email</TableCell>
                            <TableCell>Status</TableCell>{isAdmin && <TableCell align="right">Actions</TableCell>}
                        </TableRow>
                    </TableHead>
                    <TableBody>
                        {data.items.map((v) => (
                            <TableRow key={v.id} hover>
                                <TableCell>{v.id}</TableCell>
                                <TableCell>{v.vendorCode}</TableCell>
                                <TableCell>{v.name}</TableCell>
                                <TableCell>{v.category}</TableCell>
                                <TableCell>{v.contactPerson}</TableCell>
                                <TableCell>{v.email}</TableCell>
                                <TableCell>
                                    <Chip size="small" label={v.isActive ? 'Active' : 'Inactive'}
                                        color={v.isActive ? 'success' : 'default'} />
                                </TableCell>
                                {isAdmin && (
                                    <TableCell align="right">
                                        <Button size="small" onClick={() => setEditing(v)}>Edit</Button>
                                        <Button size="small" color={v.isActive ? 'error' : 'primary'} onClick={() => toggleActive(v)}>
                                            {v.isActive ? 'Deactivate' : 'Activate'}
                                        </Button>
                                    </TableCell>
                                )}
                            </TableRow>
                        ))}
                        {data.items.length === 0 && (
                            <TableRow>
                                <TableCell colSpan={8} align="center">
                                    No vendors found.{isAdmin && ' Use "Add vendor" to create one.'}
                                </TableCell>
                            </TableRow>
                        )}
                    </TableBody>
                </Table>
            </TableContainer>

            <TablePagination component="div" count={data.total} page={page} rowsPerPage={PAGE_SIZE}
                rowsPerPageOptions={[PAGE_SIZE]} onPageChange={(_, p) => setPage(p)} />

            {editing && (
                <VendorFormDialog vendor={editing} categories={categories}
                    onClose={() => setEditing(null)} onSaved={handleSaved} />
            )}
        </Paper>
    );
}

