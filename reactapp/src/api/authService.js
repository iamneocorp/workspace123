import axios from './axios.config';

export const authService = {
    login: async (username, password) => {
        const response = await axios.post('/auth/login', { username, password });
        return response.data;
    },

    register: async (userData) => {
        console.log(userData);
        const response = await axios.post('/auth/register', userData);
        return response.data;
    },

    validateToken: async (token) => {
        const response = await axios.post('/auth/validate', { token });
        return response.data;
    },

    refreshToken: async (token) => {
        const response = await axios.post('/auth/refresh', { token });
        return response.data;
    },

    changePassword: async (username, currentPassword, newPassword) => {
        const response = await axios.post('/auth/change-password', {
            username,
            currentPassword,
            newPassword,
        });
        return response.data;
    },
};
