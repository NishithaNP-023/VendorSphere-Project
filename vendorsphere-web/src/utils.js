
export function getErrorMessage(err) {
    if (!err.response) {
        return 'Cannot reach the server. Is the API running?';
    }

    const data = err.response.data;

    if (data?.message) return data.message;

    if (data?.errors) {
        return Object.values(data.errors).flat().join(' ');
    }

    return data?.title ?? 'Something went wrong.';
}
export const formatMoney = (n) =>
    n == null ? '-' : Number(n).toLocaleString('en-IN', { style: 'currency', currency: 'INR' });

export const toISODate = (d) => d.toLocaleDateString('en-CA');   // local date as YYYY-MM-DD

export const addDays = (days) => {
    const d = new Date();
    d.setDate(d.getDate() + days);
    return toISODate(d);
};

export const formatDate = (iso) =>
    iso ? new Date(`${iso}T00:00:00`).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' }) : '-';

export const formatScore = (n) => (n == null ? '-' : Number(n).toFixed(2));
export const formatDateTime = (iso) => (iso ? new Date(iso).toLocaleString('en-IN') : '-');
