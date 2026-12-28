import { useCallback, useEffect, useState } from 'react';
import {
    Alert, Box, Button, Dialog, DialogActions, DialogContent, DialogTitle, Paper, Table, TableBody,
    TableCell, TableHead, TableRow, Typography,
} from '@mui/material';
import MessageAlert from '../../MessageAlert';
import { useAuth } from '../../hooks/useAuth';
import { formatDateTime, formatScore, getErrorMessage } from '../../utils';
import { evaluationApi } from './evaluationApi';
import ClassChip from './ClassChip';

function ScoreDialog({ score, onClose }) {
    return (
        <Dialog open onClose={onClose} fullWidth maxWidth="sm">
            <DialogTitle>{score.vendorName}</DialogTitle>
            <DialogContent>
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2 }}>
                    <Typography variant="h4">{formatScore(score.overall)}</Typography>
                    <ClassChip value={score.class} />
                </Box>
                {score.reason && <Alert severity="info">{score.reason}</Alert>}
                {score.components.map((component) => (
                    <Box key={component.name} sx={{ mb: 1.5 }}>
                        <Typography><b>{component.name}</b>: {formatScore(component.score)} (weight {component.weight}%)</Typography>
                        <Typography variant="body2" color="text.secondary">{component.detail}</Typography>
                    </Box>
                ))}
            </DialogContent>
            <DialogActions><Button onClick={onClose}>Close</Button></DialogActions>
        </Dialog>
    );
}

function HistoryDialog({ vendor, items, onClose }) {
    return (
        <Dialog open onClose={onClose} fullWidth maxWidth="md">
            <DialogTitle>Score history: {vendor.vendorName}</DialogTitle>
            <DialogContent>
                <Table size="small">
                    <TableHead>
                        <TableRow>
                            <TableCell>Evaluated</TableCell><TableCell align="right">Delivery</TableCell>
                            <TableCell align="right">Quality</TableCell><TableCell align="right">Pricing</TableCell>
                            <TableCell align="right">Overall</TableCell><TableCell>Class</TableCell>
                            <TableCell align="right">Completed orders</TableCell>
                        </TableRow>
                    </TableHead>
                    <TableBody>
                        {items.map((evaluation) => (
                            <TableRow key={evaluation.id}>
                                <TableCell>{formatDateTime(evaluation.evaluatedAt)}</TableCell>
                                <TableCell align="right">{formatScore(evaluation.delivery)}</TableCell>
                                <TableCell align="right">{formatScore(evaluation.quality)}</TableCell>
                                <TableCell align="right">{formatScore(evaluation.pricing)}</TableCell>
                                <TableCell align="right">{formatScore(evaluation.overall)}</TableCell>
                                <TableCell><ClassChip value={evaluation.class} /></TableCell>
                                <TableCell align="right">{evaluation.completedOrders}</TableCell>
                            </TableRow>
                        ))}
                        {items.length === 0 && (
                            <TableRow><TableCell colSpan={7} align="center">No saved evaluations yet.</TableCell></TableRow>
                        )}
                    </TableBody>
                </Table>
            </DialogContent>
            <DialogActions><Button onClick={onClose}>Close</Button></DialogActions>
        </Dialog>
    );
}

export default function EvaluationPage() {
    const { user } = useAuth();
    const isAdmin = user.role === 'OrgAdmin';

    const [rows, setRows] = useState([]);
    const [error, setError] = useState('');
    const [notice, setNotice] = useState('');
    const [busy, setBusy] = useState(false);
    const [score, setScore] = useState(null);        // result shown in the dialog
    const [history, setHistory] = useState(null);    // { vendor, items }

    const load = useCallback(
        () => evaluationApi.scoreboard().then(setRows).catch((err) => setError(getErrorMessage(err))), []);
    useEffect(() => { load(); }, [load]);

    // Runs an action, then refreshes the table
    const runEvaluationAction = async (evaluationAction) => {
        setError('');
        setNotice('');
        setBusy(true);
        try {
            const result = await evaluationAction();
            await load();
            return result;
        } catch (err) {
            setError(getErrorMessage(err));
        } finally {
            setBusy(false);
        }
    };

    const evaluate = async (row) => {
        const result = await runEvaluationAction(() => evaluationApi.evaluate(row.vendorId));
        if (result) setScore(result);
    };

    const evaluateAll = async () => {
        const results = await runEvaluationAction(evaluationApi.runAll);
        if (results) {
            const rated = results.filter((r) => r.overall != null).length;
            setNotice(`Evaluated ${results.length} active vendors. ${rated} rated, ${results.length - rated} not yet rated.`);
        }
    };

    const showHistory = async (row) => {
        try {
            setHistory({ vendor: row, items: await evaluationApi.history(row.vendorId) });
        } catch (err) {
            setError(getErrorMessage(err));
        }
    };

    return (
        <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <Typography variant="h5" sx={{ flexGrow: 1 }}>Vendor scores</Typography>
                {isAdmin && <Button variant="contained" disabled={busy} onClick={evaluateAll}>Evaluate all vendors</Button>}
            </Box>

            <MessageAlert message={error} severity="error" onClose={() => setError('')} />
            <MessageAlert message={notice} severity="success" onClose={() => setNotice('')} />

            <Table size="small">
                <TableHead>
                    <TableRow>
                        <TableCell>Vendor</TableCell><TableCell>Class</TableCell>
                        <TableCell align="right">Overall</TableCell><TableCell align="right">Delivery</TableCell>
                        <TableCell align="right">Quality</TableCell><TableCell align="right">Pricing</TableCell>
                        <TableCell>Last evaluated</TableCell><TableCell align="right" />
                    </TableRow>
                </TableHead>
                <TableBody>
                    {rows.map((vendorScore) => (
                        <TableRow key={vendorScore.vendorId} hover>
                            <TableCell>
                                {vendorScore.vendorCode} - {vendorScore.vendorName}
                                {!vendorScore.isActive && <Typography component="span" variant="caption" color="text.secondary"> (inactive)</Typography>}
                            </TableCell>
                            <TableCell><ClassChip value={vendorScore.class} /></TableCell>
                            <TableCell align="right"><b>{formatScore(vendorScore.overall)}</b></TableCell>
                            <TableCell align="right">{formatScore(vendorScore.delivery)}</TableCell>
                            <TableCell align="right">{formatScore(vendorScore.quality)}</TableCell>
                            <TableCell align="right">{formatScore(vendorScore.pricing)}</TableCell>
                            <TableCell>{formatDateTime(vendorScore.evaluatedAt)}</TableCell>
                            <TableCell align="right">
                                <Button size="small" onClick={() => showHistory(vendorScore)}>History</Button>
                                {isAdmin && <Button size="small" disabled={busy} onClick={() => evaluate(vendorScore)}>Evaluate</Button>}
                            </TableCell>
                        </TableRow>
                    ))}
                    {rows.length === 0 && <TableRow><TableCell colSpan={8} align="center">No vendors yet.</TableCell></TableRow>}
                </TableBody>
            </Table>

            {score && <ScoreDialog score={score} onClose={() => setScore(null)} />}
            {history && <HistoryDialog vendor={history.vendor} items={history.items} onClose={() => setHistory(null)} />}
        </Paper>
    );
}