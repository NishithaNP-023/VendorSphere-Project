import { Chip } from '@mui/material';

const LABELS = { Pending: 'Pending', PartiallyDelivered: 'Partially Delivered', Completed: 'Completed', Cancelled: 'Cancelled' };
const COLORS = { Pending: 'warning', PartiallyDelivered: 'info', Completed: 'success', Cancelled: 'default' };

export default function StatusChip({ status, isOverdue }) {
    return (
        <>
            <Chip size="small" label={LABELS[status] ?? status} color={COLORS[status] ?? 'default'} />
            {isOverdue && <Chip size="small" label="Overdue" color="error" sx={{ ml: 0.5 }} />}
        </>
    );
}