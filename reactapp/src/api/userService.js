import axios from './axios.config';

export const userService = {
    getUserById: async (id) => {
        const response = await axios.get(`/users/${id}`);
        return response.data;
    },

    getAllUsers: async (page = 0, size = 10) => {
        const response = await axios.get('/users', { params: { page, size } });
        return response.data;
    },

    getAllSellers: async () => {
        const response = await axios.get('/users/sellers');
        return response.data;
    },

    getAllCustomers: async () => {
        const response = await axios.get('/users/customers');
        return response.data;
    },

    getUserByUsername: async (username) => {
        const response = await axios.get(`/users/username/${username}`);
        return response.data;
    },

    updateUser: async (id, userData) => {
        const response = await axios.put(`/users/${id}`, userData);
        return response.data;
    },

    updateUserRole: async (id, role) => {
        const response = await axios.put(`/users/${id}/role`, { role });
        return response.data;
    },
};
