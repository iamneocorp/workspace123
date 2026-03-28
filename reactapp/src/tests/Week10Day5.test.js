// Week 12 Day 1: React Foundations
// Validates rendered HTML output of Home and ProductCard components

import React from 'react';
import { render, screen, waitFor } from '@testing-library/react';
import '@testing-library/jest-dom';
import { MemoryRouter } from 'react-router-dom';

// Mock axios
jest.mock('axios', () => ({
    create: jest.fn(() => ({
        get: jest.fn(),
        post: jest.fn(),
        put: jest.fn(),
        delete: jest.fn(),
        interceptors: {
            request: { use: jest.fn(), eject: jest.fn() },
            response: { use: jest.fn(), eject: jest.fn() }
        }
    }))
}));

// Mock service files used by Home
jest.mock('../api/productService', () => ({
    productService: {
        getFeaturedProducts: jest.fn().mockResolvedValue([]),
        getProducts: jest.fn().mockResolvedValue({ data: [], totalCount: 0 })
    }
}));

jest.mock('../api/categoryService', () => ({
    categoryService: {
        getAllCategories: jest.fn().mockResolvedValue([])
    }
}));

// Mock react-toastify
jest.mock('react-toastify', () => ({
    toast: { success: jest.fn(), error: jest.fn(), info: jest.fn() },
    ToastContainer: () => null
}));

// Mock AuthContext with default null user
jest.mock('../context/AuthContext', () => {
    const React = require('react');
    const AuthContext = React.createContext({
        user: null,
        login: jest.fn(),
        logout: jest.fn(),
        isAdmin: jest.fn(() => false),
        isSeller: jest.fn(() => false),
        isCustomer: jest.fn(() => false),
        loading: false
    });
    return { AuthContext, AuthProvider: ({ children }) => children };
});

// Mock CartContext with empty cart
jest.mock('../context/CartContext', () => {
    const React = require('react');
    const CartContext = React.createContext({
        cartItems: [],
        loading: false,
        addToCart: jest.fn(),
        removeFromCart: jest.fn(),
        updateQuantity: jest.fn(),
        clearCart: jest.fn(),
        getCartTotal: jest.fn(() => 0),
        getCartItemCount: jest.fn(() => 0),
        fetchCart: jest.fn()
    });
    return { CartContext, CartProvider: ({ children }) => children };
});

import Home from '../pages/Home';
import ProductCard from '../components/product/ProductCard';

describe('Week 10 Day 5 - React Foundations', () => {

    test('Week10_Day5_test1_home_renders_welcome_heading', async () => {
        render(<MemoryRouter><Home /></MemoryRouter>);
        // await waitFor(() => {
            expect(await screen.findByText('Welcome to MarketPlace')).toBeInTheDocument();
        // });
    });

    test('Week10_Day5_test2_home_renders_start_shopping_link', async () => {
        render(<MemoryRouter><Home /></MemoryRouter>);
        // await waitFor(() => {
            expect(await screen.findByText(/Start Shopping/i)).toBeInTheDocument();
        // });
    });

    test('Week10_Day5_test3_home_renders_become_seller_link', async () => {
        render(<MemoryRouter><Home /></MemoryRouter>);
        // await waitFor(() => {
            expect(await screen.findByText(/Become a Seller/i)).toBeInTheDocument();
        // });
    });

    test('Week10_Day5_test4_home_renders_free_shipping_feature', async () => {
        render(<MemoryRouter><Home /></MemoryRouter>);
        // await waitFor(() => {
            expect(await screen.findByText('Free Shipping')).toBeInTheDocument();
        // });
    });

    test('Week10_Day5_test5_home_renders_secure_payment_feature', async () => {
        render(<MemoryRouter><Home /></MemoryRouter>);
        // await waitFor(() => {
            expect(await screen.findByText('Secure Payment')).toBeInTheDocument();
        // });
    });

    test('Week10_Day5_test6_productcard_renders_product_name',async () => {
        const mockProduct = {
            id: 1,
            name: 'Test Laptop',
            price: 999.99,
            rating: 4,
            reviewCount: 10,
            stockQuantity: 5
        };
        render(<MemoryRouter><ProductCard product={mockProduct} /></MemoryRouter>);
        expect( await screen.findByText('Test Laptop')).toBeInTheDocument();
    });

    test('Week10_Day5_test7_productcard_renders_formatted_price', async () => {
        const mockProduct = {
            id: 1,
            name: 'Test Laptop',
            price: 999.99,
            rating: 4,
            reviewCount: 10,
            stockQuantity: 5
        };
        render(<MemoryRouter><ProductCard product={mockProduct} /></MemoryRouter>);
        expect( await screen.findByText('$999.99')).toBeInTheDocument();
    });

});
