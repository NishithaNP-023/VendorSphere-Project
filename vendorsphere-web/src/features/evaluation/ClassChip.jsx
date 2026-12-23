import { Chip } from '@mui/material';

const COLORS = {
    Excellent: 'success', Good: 'primary', Average: 'warning', 'Needs Improvement': 'error', 'Not Yet Rated': 'default',
};

export default function ClassChip({ value }) {
    return <Chip size="small" label={value} color={COLORS[value] ?? 'default'} />;
}