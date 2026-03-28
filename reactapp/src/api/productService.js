import axios from './axios.config';

export const productService = {
    getProducts: async (pageNumber = 1, pageSize = 12) => {
        const response = await axios.get('/Product', {
            params: { pageNumber, pageSize },
        });
        return response.data;
    },

    getProductById: async (id) => {
        const response = await axios.get(`/Product/${id}`);
        return response.data;
    },

    searchProducts: async (filters) => {
        const response = await axios.get('/Product/search', { params: filters });
        return response.data;
    },

    getFeaturedProducts: async (count = 10) => {
        const response = await axios.get('/Product/featured', { params: { count } });
        return response.data;
    },

    getProductsByCategory: async (categoryId) => {
        const response = await axios.get(`/Product/category/${categoryId}`);
        return response.data;
    },

    createProduct: async (productData) => {
        const response = await axios.post('/Product', productData);
        return response.data;
    },

    updateProduct: async (id, productData) => {
        const response = await axios.put(`/Product/${id}`, productData);
        return response.data;
    },

    updateStock: async (id, stockQuantity) => {
        const response = await axios.patch(`/Product/${id}/stock`, stockQuantity, {
            headers: { 'Content-Type': 'application/json' }
        });
        return response.data;
    },

    activateProduct: async (id) => {
        const response = await axios.patch(`/Product/${id}/activate`);
        return response.data;
    },

    deactivateProduct: async (id) => {
        const response = await axios.patch(`/Product/${id}/deactivate`);
        return response.data;
    },

    deleteProduct: async (id) => {
        const response = await axios.delete(`/Product/${id}`);
        return response.data;
    },
};
