import api from '../../api';

export const evaluationApi = {
    scoreboard: () => api.get('/evaluations').then((r) => r.data),
    history: (vendorId) => api.get(`/evaluations/vendors/${vendorId}/history`).then((r) => r.data),
    evaluate: (vendorId) => api.post(`/evaluations/vendors/${vendorId}`).then((r) => r.data),
    runAll: () => api.post('/evaluations/run-all').then((r) => r.data),
};

export const settingsApi = {
    get: () => api.get('/settings').then((r) => r.data),
    update: (body) => api.put('/settings', body).then((r) => r.data),
};