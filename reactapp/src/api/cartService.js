import axios from './axios.config';

export const cartService = {
    getCart: async (userId) => {
        const response = await axios.get(`/cart/user/${userId}`);
        return response.data;
    },

    addToCart: async (data) => {
        const response = await axios.post('/cart/add', data);
        return response.data;
    },

    removeFromCart: async (userId, productId) => {
        const response = await axios.delete('/cart/remove', {
            params: { userId, productId },
        });
        return response.data;
    },

    updateQuantity: async (data) => {
        const response = await axios.put('/cart/update', data);
        return response.data;
    },

    clearCart: async (userId) => {
        const response = await axios.delete(`/cart/clear/${userId}`);
        return response.data;
    },
};
