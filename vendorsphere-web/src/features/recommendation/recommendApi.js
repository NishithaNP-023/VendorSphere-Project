import api from '../../api';

export const recommendApi = {
    priorities: () => api.get('/recommendations/priorities').then((r) => r.data),
    recommend: (body) => api.post('/recommendations', body).then((r) => r.data),
};