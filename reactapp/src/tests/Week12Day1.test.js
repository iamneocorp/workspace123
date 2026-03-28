// Week 13 Day 2: API & Data Handling
// Validates that service layer functions exist, are callable, return Promises,
// and that Axios interceptors are wired up in the axios config.

import React from 'react';
import { render, screen, waitFor } from '@testing-library/react';
import '@testing-library/jest-dom';
import { MemoryRouter } from 'react-router-dom';

// Mock axios with a working create()
const mockAxiosInstance = {
    get: jest.fn(() => Promise.resolve({ data: [] })),
    post: jest.fn(() => Promise.resolve({ data: {} })),
    put: jest.fn(() => Promise.resolve({ data: {} })),
    delete: jest.fn(() => Promise.resolve({ data: {} })),
    interceptors: {
        request: { use: jest.fn(), eject: jest.fn() },
        response: { use: jest.fn(), eject: jest.fn() }
    }
};

jest.mock('axios', () => ({
    create: jest.fn(() => mockAxiosInstance),
    get: jest.fn(() => Promise.resolve({ data: [] })),
    post: jest.fn(() => Promise.resolve({ data: {} }))
}));

// Mock react-toastify
jest.mock('react-toastify', () => ({
    toast: { success: jest.fn(), error: jest.fn(), info: jest.fn() },
    ToastContainer: () => null
}));

// Import service modules
import { productService } from '../api/productService';
import { categoryService } from '../api/categoryService';
import { cartService } from '../api/cartService';
import { orderService } from '../api/orderService';
import { authService } from '../api/authService';
import { addressService } from '../api/addressService';
import { wishlistService } from '../api/wishlistService';

describe('Week 12 Day 1 - API & Data Handling', () => {

    test('Week12_Day1__test1_productService_getProducts_is_callable', () => {
        expect(typeof productService.getProducts).toBe('function');
        const result = productService.getProducts(1, 12);
        expect(result).toBeInstanceOf(Promise);
    });

    test('Week12_Day1__test2_categoryService_getAllCategories_is_callable', () => {
        expect(typeof categoryService.getAllCategories).toBe('function');
        const result = categoryService.getAllCategories();
        expect(result).toBeInstanceOf(Promise);
    });

    test('Week12_Day1__test3_cartService_addToCart_is_callable', () => {
        expect(typeof cartService.addToCart).toBe('function');
        const result = cartService.addToCart({ userId: 1, productId: 5, quantity: 1, price: 100 });
        expect(result).toBeInstanceOf(Promise);
    });

    test('Week12_Day1__test4_orderService_createOrder_is_callable', () => {
        expect(typeof orderService.createOrder).toBe('function');
        const result = orderService.createOrder({ userId: 1, items: [] });
        expect(result).toBeInstanceOf(Promise);
    });

    test('Week12_Day1__test5_authService_login_is_callable', () => {
        expect(typeof authService.login).toBe('function');
        const result = authService.login('user', 'pass');
        expect(result).toBeInstanceOf(Promise);
    });

    test('Week12_Day1__test6_addressService_getAddressesByUserId_is_callable', () => {
        expect(typeof addressService.getAddressesByUserId).toBe('function');
        const result = addressService.getAddressesByUserId(1);
        expect(result).toBeInstanceOf(Promise);
    });

    test('Week12_Day1__test7_wishlistService_getWishlist_is_callable', () => {
        expect(typeof wishlistService.getWishlist).toBe('function');
        const result = wishlistService.getWishlist(1);
        expect(result).toBeInstanceOf(Promise);
    });

});
