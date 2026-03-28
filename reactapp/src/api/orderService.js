import axios from './axios.config';

export const orderService = {
    createOrder: async (orderData) => {
        const response = await axios.post('/orders', orderData);
        return response.data;
    },

    getOrdersByUserId: async (userId) => {
        const response = await axios.get(`/orders/user/${userId}`);
        return response.data;
    },

    getOrderById: async (id) => {
        const response = await axios.get(`/orders/${id}`);
        return response.data;
    },

    getAllOrders: async () => {
        const response = await axios.get('/orders');
        return response.data;
    },

    getSellerOrders: async () => {
        const response = await axios.get('/orders/seller/my-orders');
        return response.data;
    },

    updateOrderStatus: async (id, status) => {
        const response = await axios.put(`/orders/${id}/status`, { status });
        return response.data;
    },
    getOrderItems: async (orderId) => {
        const response = await axios.get(`/orders/${orderId}/items`);
        return response.data;
    },
};
