import { useEffect, useMemo, useState } from 'react';
import {
    Box, Button, Chip, FormControl, InputLabel, MenuItem, Paper, Select, Table, TableBody,
    TableCell, TableContainer, TableHead, TablePagination, TableRow, TextField, Typography,
} from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { useAuth } from '../../hooks/useAuth';
import { usePagedList } from '../../hooks/usePagedList';
import { formatMoney } from '../../utils';
import { productApi } from './productApi';
import ProductFormDialog from './ProductFormDialog';
import { useConfirmedAction } from '../../hooks/useConfirmedAction';
const PAGE_SIZE = 10;

export default function ProductsPage() {
    const { user } = useAuth();
    const isAdmin = user.role === 'OrgAdmin';

    const [filters, setFilters] = useState({ search: '', category: '', status: '' });
    const [categories, setCategories] = useState([]);
    const [dialog, setDialog] = useState(null);       
    const [actionError, setActionError] = useState('');

    const params = useMemo(() => ({
        search: filters.search || undefined,
        category: filters.category || undefined,
        isActive: filters.status === '' ? undefined : filters.status === 'active',
    }), [filters]);

    const { data, page, setPage, error, setError, reload } = usePagedList(productApi.search, params, PAGE_SIZE);

    const loadCategories = () => productApi.categories().then(setCategories).catch(() => { });
    useEffect(() => { loadCategories(); }, []);

    const changeFilter = (key) => (e) => {
        setFilters((f) => ({ ...f, [key]: e.target.value }));
        setPage(0);
    };

    const act = useConfirmedAction(reload, setActionError);
    const toggleActive = async (product) => {
        await act({
            title: product.isActive ? 'Deactivate product?' : 'Activate product?',
            message: product.isActive
                ? `${product.name} will no longer be offered for new orders.`
                : `${product.name} will be offered for new orders again.`,
            confirmText: product.isActive ? 'Deactivate' : 'Activate',
            danger: product.isActive,
            run: () => productApi.setActive(product.id, !product.isActive),
            successMessage: product.isActive
                ? 'Product deactivated successfully.'
                : 'Product activated successfully.',
        });
    };

    const handleSaved = () => { setDialog(null); reload(); loadCategories(); };

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <Typography variant="h5" sx={{ flexGrow: 1 }}>Products</Typography>
                {isAdmin && <Button variant="contained" onClick={() => setDialog({})}>Add product</Button>}
            </Box>

            <Box sx={{ display: 'flex', gap: 2, mb: 2, flexWrap: 'wrap' }}>
                <TextField size="small" label="Search by ID or name" value={filters.search}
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

            <MessageAlert message={error || actionError} severity="error" onClose={() => { setError(''); setActionError(''); }} sx={{ mb: 2 }} />

            <TableContainer>
                <Table size="small">
                    <TableHead>
                        <TableRow>
                            <TableCell>ID</TableCell><TableCell>Name</TableCell><TableCell>Category</TableCell>
                            <TableCell align="right">Vendors</TableCell><TableCell align="right">Lowest price</TableCell>
                            <TableCell>Status</TableCell><TableCell align="right">Actions</TableCell>
                        </TableRow>
                    </TableHead>
                    <TableBody>
                        {data.items.map((p) => (
                            <TableRow key={p.id} hover>
                                <TableCell>{p.id}</TableCell>
                                <TableCell>{p.name}</TableCell>
                                <TableCell>{p.category}</TableCell>
                                <TableCell align="right">{p.vendorCount}</TableCell>
                                <TableCell align="right">{formatMoney(p.lowestPrice)}</TableCell>
                                <TableCell>
                                    <Chip size="small" label={p.isActive ? 'Active' : 'Inactive'}
                                        color={p.isActive ? 'success' : 'default'} />
                                </TableCell>
                                <TableCell align="right">
                                    <Button size="small" onClick={() => setDialog({ id: p.id })}>{isAdmin ? 'Edit' : 'View'}</Button>
                                    {isAdmin && (
                                        <Button size="small" color={p.isActive ? 'error' : 'primary'} onClick={() => toggleActive(p)}>
                                            {p.isActive ? 'Deactivate' : 'Activate'}
                                        </Button>
                                    )}
                                </TableCell>
                            </TableRow>
                        ))}
                        {data.items.length === 0 && (
                            <TableRow>
                                <TableCell colSpan={7} align="center">
                                    No products found.{isAdmin && ' Use "Add product" to create one.'}
                                </TableCell>
                            </TableRow>
                        )}
                    </TableBody>
                </Table>
            </TableContainer>

            <TablePagination component="div" count={data.total} page={page} rowsPerPage={PAGE_SIZE}
                rowsPerPageOptions={[PAGE_SIZE]} onPageChange={(_, p) => setPage(p)} />

            {dialog && (
                <ProductFormDialog productId={dialog.id} categories={categories} readOnly={!isAdmin}
                    onClose={() => setDialog(null)} onSaved={handleSaved} />
            )}
        </Paper>
    );
}