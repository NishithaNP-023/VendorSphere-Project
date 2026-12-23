import api from '../../api';

export const productApi = {
    search: (params) => api.get('/products', { params }).then((r) => r.data),
    categories: () => api.get('/products/categories').then((r) => r.data),
    get: (id) => api.get(`/products/${id}`).then((r) => r.data),
    create: (body) => api.post('/products', body).then((r) => r.data),
    update: (id, body) => api.put(`/products/${id}`, body).then((r) => r.data),
    setActive: (id, active) => api.patch(`/products/${id}/${active ? 'activate' : 'deactivate'}`),
    byVendor: (vendorId) => api.get(`/products/by-vendor/${vendorId}`).then((r) => r.data),
};