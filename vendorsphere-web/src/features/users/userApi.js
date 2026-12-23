import api from '../../api';

export const userApi = {
    list: () => api.get('/users').then((r) => r.data),
    create: (body) => api.post('/users', body).then((r) => r.data),
    setActive: (id, active) => api.patch(`/users/${id}/${active ? 'activate' : 'deactivate'}`),
    resetPassword: (id, password) => api.post(`/users/${id}/reset-password`, { password }),
};