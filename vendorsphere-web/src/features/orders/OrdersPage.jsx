import { useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import {
    Box, Button, Checkbox, FormControl, FormControlLabel, InputLabel, MenuItem, Paper, Select, Table,
    TableBody, TableCell, TableContainer, TableHead, TablePagination, TableRow, TextField, Typography,
} from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { useAuth } from '../../hooks/useAuth';
import { usePagedList } from '../../hooks/usePagedList';
import { formatDate, formatMoney } from '../../utils';
import { orderApi } from './orderApi';
import StatusChip from './StatusChip';

const PAGE_SIZE = 10;

export default function OrdersPage() {
    const { user } = useAuth();
    const isOfficer = user.role === 'Officer';
    const [filters, setFilters] = useState({ search: '', status: '', overdueOnly: false });

    const params = useMemo(() => ({
        search: filters.search || undefined,
        status: filters.status || undefined,
        overdue: filters.overdueOnly ? true : undefined,
    }), [filters]);

    const { data, page, setPage, error, setError } = usePagedList(orderApi.search, params, PAGE_SIZE);

    const changeFilter = (key) => (e) => {
        const value = key === 'overdueOnly' ? e.target.checked : e.target.value;
        setFilters((f) => ({ ...f, [key]: value }));
        setPage(0);
    };

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <Typography variant="h5" sx={{ flexGrow: 1 }}>Purchase orders</Typography>
                {isOfficer && <Button variant="contained" component={Link} to="/orders/new">New order</Button>}
            </Box>

            <Box sx={{ display: 'flex', gap: 2, mb: 2, flexWrap: 'wrap', alignItems: 'center' }}>
                <TextField size="small" label="Search by PO number or vendor" value={filters.search}
                    onChange={changeFilter('search')} sx={{ minWidth: 280 }} />
                <FormControl size="small" sx={{ minWidth: 180 }}>
                    <InputLabel>Status</InputLabel>
                    <Select label="Status" value={filters.status} onChange={changeFilter('status')}>
                        <MenuItem value="">All</MenuItem>
                        <MenuItem value="Pending">Pending</MenuItem>
                        <MenuItem value="PartiallyDelivered">Partially Delivered</MenuItem>
                        <MenuItem value="Completed">Completed</MenuItem>
                        <MenuItem value="Cancelled">Cancelled</MenuItem>
                    </Select>
                </FormControl>
                <FormControlLabel label="Overdue only"
                    control={<Checkbox checked={filters.overdueOnly} onChange={changeFilter('overdueOnly')} />} />
            </Box>

            <MessageAlert message={error} severity="error" onClose={() => setError('')} />

            <TableContainer>
                <Table size="small">
                    <TableHead>
                        <TableRow>
                            <TableCell>PO number</TableCell><TableCell>Vendor</TableCell><TableCell>Order date</TableCell>
                            <TableCell>Expected</TableCell><TableCell>Status</TableCell>
                            <TableCell align="right">Accepted / ordered</TableCell>
                            <TableCell align="right">Total</TableCell><TableCell align="right" />
                        </TableRow>
                    </TableHead>
                    <TableBody>
                        {data.items.map((o) => (
                            <TableRow key={o.id} hover>
                                <TableCell>{o.poNumber}</TableCell>
                                <TableCell>{o.vendorName}</TableCell>
                                <TableCell>{formatDate(o.orderDate)}</TableCell>
                                <TableCell>{formatDate(o.expectedDate)}</TableCell>
                                <TableCell><StatusChip status={o.status} isOverdue={o.isOverdue} /></TableCell>
                                <TableCell align="right">{o.acceptedQty} / {o.orderedQty}</TableCell>
                                <TableCell align="right">{formatMoney(o.total)}</TableCell>
                                <TableCell align="right">
                                    <Button size="small" component={Link} to={`/orders/${o.id}`}>Open</Button>
                                </TableCell>
                            </TableRow>
                        ))}
                        {data.items.length === 0 && (
                            <TableRow><TableCell colSpan={8} align="center">No orders found.</TableCell></TableRow>
                        )}
                    </TableBody>
                </Table>
            </TableContainer>

            <TablePagination component="div" count={data.total} page={page} rowsPerPage={PAGE_SIZE}
                rowsPerPageOptions={[PAGE_SIZE]} onPageChange={(_, p) => setPage(p)} />
        </Paper>
    );
}