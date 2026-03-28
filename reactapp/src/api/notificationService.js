import axios from './axios.config';

export const notificationService = {
    createNotification: async (data) => {
        const response = await axios.post('/notifications/create', data);
        return response.data;
    },

    getNotificationsByUserId: async (userId) => {
        const response = await axios.get(`/notifications/user/${userId}`);
        return response.data;
    },

    // Alias for consistency
    getUserNotifications: async (userId) => {
        const response = await axios.get(`/notifications/user/${userId}`);
        return response.data;
    },

    getUnreadNotifications: async (userId) => {
        const response = await axios.get(`/notifications/user/${userId}/unread`);
        return response.data;
    },

    markAsRead: async (id) => {
        const response = await axios.put(`/notifications/${id}/read`);
        return response.data;
    },

    markAllAsRead: async (userId) => {
        const response = await axios.put(`/notifications/user/${userId}/read-all`);
        return response.data;
    },

    deleteNotification: async (id) => {
        const response = await axios.delete(`/notifications/${id}`);
        return response.data;
    },
};
