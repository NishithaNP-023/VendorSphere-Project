import { useConfirm } from '../ConfirmContext';

export function useConfirmedAction(reload, showMessage) {
    const confirm = useConfirm();

    return async ({ title, message, confirmText, danger, run, successMessage }) => {
        if (!(await confirm({ title, message, confirmText, danger }))) return;
        try {
            await run();
            await reload();
            showMessage(successMessage, 'success');
        } catch (error) {
            showMessage(error.response?.data?.message ?? 'Something went wrong.');
        }
    };
}