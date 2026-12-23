import api from '../../api';

export const vendorApi = {
    search: (params) => api.get('/vendors', { params }).then((r) => r.data),
    categories: () => api.get('/vendors/categories').then((r) => r.data),
    create: (body) => api.post('/vendors', body).then((r) => r.data),
    update: (id, body) => api.put(`/vendors/${id}`, body).then((r) => r.data),
    setActive: (id, active) => api.patch(`/vendors/${id}/${active ? 'activate' : 'deactivate'}`),
};