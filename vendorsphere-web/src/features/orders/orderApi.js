import api from '../../api';

export const orderApi = {
    search: (params) => api.get('/orders', { params }).then((r) => r.data),
    get: (id) => api.get(`/orders/${id}`).then((r) => r.data),
    create: (body) => api.post('/orders', body).then((r) => r.data),
    cancel: (id) => api.post(`/orders/${id}/cancel`).then((r) => r.data),
    recordDelivery: (orderId, body) => api.post(`/orders/${orderId}/deliveries`, body).then((r) => r.data),
};