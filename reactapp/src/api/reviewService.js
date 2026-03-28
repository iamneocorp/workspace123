import axios from './axios.config';

export const reviewService = {
    getAllReviews: async () => {
        const response = await axios.get('/Review');
        return response.data;
    },

    getReviewById: async (id) => {
        const response = await axios.get(`/Review/${id}`);
        return response.data;
    },

    getProductReviews: async (productId) => {
        const response = await axios.get(`/Review/product/${productId}`);
        return response.data;
    },

    getUserReviews: async (userId) => {
        const response = await axios.get(`/Review/user/${userId}`);
        return response.data;
    },

    getProductReviewStats: async (productId) => {
        const response = await axios.get(`/Review/product/${productId}/stats`);
        return response.data;
    },

    createReview: async (reviewData) => {
        const response = await axios.post('/Review', reviewData);
        return response.data;
    },

    updateReview: async (id, reviewData) => {
        const response = await axios.put(`/Review/${id}`, reviewData);
        return response.data;
    },

    deleteReview: async (id) => {
        const response = await axios.delete(`/Review/${id}`);
        return response.data;
    },

    deleteUserProductReview: async (productId, userId) => {
        const response = await axios.delete(`/Review/product/${productId}/user/${userId}`);
        return response.data;
    },
};
