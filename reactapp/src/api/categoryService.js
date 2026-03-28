import axios from './axios.config';

export const categoryService = {
    getAllCategories: async () => {
        const response = await axios.get('/Category');
        return response.data;
    },

    getCategoryById: async (id) => {
        const response = await axios.get(`/Category/${id}`);
        return response.data;
    },

    searchCategories: async (name) => {
        const response = await axios.get('/Category/search', { params: { name } });
        return response.data;
    },

    getCategoryProducts: async (id) => {
        const response = await axios.get(`/Category/${id}/products`);
        return response.data;
    },

    createCategory: async (categoryData) => {
        const response = await axios.post('/Category', categoryData);
        return response.data;
    },

    updateCategory: async (id, categoryData) => {
        const response = await axios.put(`/Category/${id}`, categoryData);
        return response.data;
    },

    deleteCategory: async (id) => {
        const response = await axios.delete(`/Category/${id}`);
        return response.data;
    },
};
