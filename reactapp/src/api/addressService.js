import axios from './axios.config';

export const addressService = {
    createAddress: async (addressData) => {
        const response = await axios.post('/users/addresses', addressData);
        return response.data;
    },

    getAddressesByUserId: async (userId) => {
        const response = await axios.get(`/users/addresses/user/${userId}`);
        return response.data;
    },

    getAddressById: async (id) => {
        const response = await axios.get(`/users/addresses/${id}`);
        return response.data;
    },

    updateAddress: async (id, addressData) => {
        const response = await axios.put(`/users/addresses/${id}`, addressData);
        return response.data;
    },

    deleteAddress: async (id) => {
        const response = await axios.delete(`/users/addresses/${id}`);
        return response.data;
    },
};
