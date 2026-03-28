import axios from './axios.config';

export const paymentService = {
    processPayment: async (paymentData) => {
        const response = await axios.post('/payments', paymentData);
        return response.data;
    },

    getPaymentsByUserId: async (userId) => {
        const response = await axios.get(`/payments/user/${userId}`);
        return response.data;
    },

    getPaymentsByOrderId: async (orderId) => {
        const response = await axios.get(`/payments/order/${orderId}`);
        return response.data;
    },

    getPaymentById: async (id) => {
        const response = await axios.get(`/payments/${id}`);
        return response.data;
    },
};
