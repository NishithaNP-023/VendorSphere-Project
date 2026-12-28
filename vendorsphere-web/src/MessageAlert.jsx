import { useEffect } from 'react';
import { Alert } from '@mui/material';

export default function MessageAlert({ message, severity = 'success', onClose, sx }) {
    useEffect(() => {
        if (!message) return;

        const timer = setTimeout(() => {
            onClose();
        }, 5000);

        return () => clearTimeout(timer);
    }, [message, onClose]);

    if (!message) return null;

    return (
        <Alert
            severity={severity}
            onClose={onClose}
            sx={{ width: '100%', ...sx }}
        >
            {message}
        </Alert>
    );
}
