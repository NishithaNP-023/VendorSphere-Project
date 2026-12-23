/* eslint-disable react-refresh/only-export-components */
import { createContext, useCallback, useContext, useRef, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogContentText, DialogTitle } from '@mui/material';

const ConfirmContext = createContext(null);

// Usage: const confirm = useConfirm();  const ok = await confirm({ title, message, confirmText, danger });
export const useConfirm = () => useContext(ConfirmContext);

export function ConfirmProvider({ children }) {
    const [state, setState] = useState({ open: false, options: {} });
    const resolver = useRef(null);

    const confirm = useCallback(
        (options) => new Promise((resolve) => {
            resolver.current = resolve;
            setState({ open: true, options });
        }),
        []
    );

    const close = (result) => {
        resolver.current?.(result);
        resolver.current = null;
        setState((s) => ({ ...s, open: false }));   // options stay, so the text doesn't blank while the dialog fades out
    };

    const { title, message, confirmText = 'Confirm', cancelText = 'Cancel', danger = false } = state.options;

    return (
        <ConfirmContext.Provider value={confirm}>
            {children}
            <Dialog open={state.open} onClose={() => close(false)} maxWidth="xs" fullWidth>
                <DialogTitle>{title ?? 'Are you sure?'}</DialogTitle>
                <DialogContent>
                    <DialogContentText>{message}</DialogContentText>
                </DialogContent>
                <DialogActions>
                    {/* For risky actions the focus starts on Cancel, so a stray Enter key can't confirm */}
                    <Button onClick={() => close(false)} autoFocus={danger}>{cancelText}</Button>
                    <Button variant="contained" color={danger ? 'error' : 'primary'} onClick={() => close(true)} autoFocus={!danger}>
                        {confirmText}
                    </Button>
                </DialogActions>
            </Dialog>
        </ConfirmContext.Provider>
    );
}