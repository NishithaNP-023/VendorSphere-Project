import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Alert, Box, Button, Paper, Table, TableBody, TableCell, TableHead, TableRow, Typography } from '@mui/material';
import MessageAlert from '../../MessageAlert';
import api from '../../api';
import { formatDate, formatMoney, getErrorMessage } from '../../utils';
import StatusChip from '../orders/StatusChip';

const StatCard = ({ label, value, color }) => (
    <Paper sx={{ p: 2 }}>
        <Typography variant="body2" color="text.secondary">{label}</Typography>
        <Typography variant="h5" color={color}>{value}</Typography>
    </Paper>
);

function OrdersTable({ title, orders, empty }) {
    return (
        <Paper sx={{ p: 2 }}>
            <Typography variant="subtitle1" sx={{ mb: 1 }}>{title}</Typography>
            <Table size="small">
                <TableHead>
                    <TableRow>
                        <TableCell>PO</TableCell><TableCell>Vendor</TableCell><TableCell>Expected</TableCell>
                        <TableCell>Status</TableCell><TableCell align="right">Total</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {orders.map((o) => (
                        <TableRow key={o.id} hover>
                            <TableCell><Link to={`/orders/${o.id}`}>{o.poNumber}</Link></TableCell>
                            <TableCell>{o.vendorName}</TableCell>
                            <TableCell>{formatDate(o.expectedDate)}</TableCell>
                            <TableCell><StatusChip status={o.status} isOverdue={o.isOverdue} /></TableCell>
                            <TableCell align="right">{formatMoney(o.total)}</TableCell>
                        </TableRow>
                    ))}
                    {orders.length === 0 && <TableRow><TableCell colSpan={5} align="center">{empty}</TableCell></TableRow>}
                </TableBody>
            </Table>
        </Paper>
    );
}

export default function DashboardPage() {
    const [data, setData] = useState(null);
    const [error, setError] = useState('');

    useEffect(() => {
        api.get('/dashboard').then((r) => setData(r.data)).catch((err) => setError(getErrorMessage(err)));
    }, []);

    if (!data) return error ? <MessageAlert message={error} severity="error" onClose={() => setError('')} /> : <Typography>Loading...</Typography>;

    return (
        <Box sx={{ display: 'grid', gap: 2 }}>
            <Typography variant="h5">Dashboard</Typography>

            {data.overdueOrders > 0 && (
                <Alert severity="error" action={<Button color="inherit" size="small" component={Link} to="/orders">View orders</Button>}>
                    {data.overdueOrders} order(s) are overdue. Follow up with the vendors listed below.
                </Alert>
            )}

            <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))', gap: 2 }}>
                <StatCard label={`Active vendors (of ${data.totalVendors})`} value={data.activeVendors} />
                <StatCard label="Total orders" value={data.totalOrders} />
                <StatCard label="Open orders" value={data.pendingOrders + data.partiallyDeliveredOrders} />
                <StatCard label="Overdue orders" value={data.overdueOrders} color={data.overdueOrders > 0 ? 'error' : undefined} />
                <StatCard label="Completed orders" value={data.completedOrders} />
                <StatCard label="Procurement value" value={formatMoney(data.procurementValue)} />
            </Box>

            <Typography variant="body2" color="text.secondary">
                Pending {data.pendingOrders} | Partially delivered {data.partiallyDeliveredOrders} |
                Completed {data.completedOrders} | Cancelled {data.cancelledOrders} | Inactive vendors {data.inactiveVendors}
            </Typography>

            <OrdersTable title="Overdue orders" orders={data.overdueList} empty="No overdue orders." />
            <OrdersTable title="Recent orders" orders={data.recentOrders} empty="No orders yet." />
        </Box>
    );
}