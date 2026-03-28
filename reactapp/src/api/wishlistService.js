import axios from './axios.config';

export const wishlistService = {
    addToWishlist: async (data) => {
        const response = await axios.post('/users/wishlist', data);
        return response.data;
    },

    getWishlist: async (userId) => {
        const response = await axios.get(`/users/wishlist/user/${userId}`);
        return response.data;
    },

    checkProductInWishlist: async (userId, productId) => {
        const response = await axios.get('/users/wishlist/check', {
            params: { userId, productId },
        });
        return response.data;
    },

    removeFromWishlist: async (userId, productId) => {
        const response = await axios.delete('/users/wishlist', {
            params: { userId, productId },
        });
        return response.data;
    },

    clearWishlist: async (userId) => {
        const response = await axios.delete(`/users/wishlist/user/${userId}`);
        return response.data;
    },
};
