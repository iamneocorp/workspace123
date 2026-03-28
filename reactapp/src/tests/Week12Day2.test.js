// Week 13 Day 3: Redux Toolkit Core
// Validates Navbar component rendering based on role-based context values.
// NOTE: No store or userSlice tests — focuses entirely on component-level rendering.

import React from 'react';
import { render, screen } from '@testing-library/react';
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

// Mock react-toastify
jest.mock('react-toastify', () => ({
    toast: { success: jest.fn(), error: jest.fn(), info: jest.fn() },
    ToastContainer: () => null
}));

jest.mock('../api/notificationService', () => ({
    notificationService: {
        getUserNotifications: jest.fn().mockResolvedValue([]),
        getUnreadCount: jest.fn().mockResolvedValue(0)
    }
}));

// Mock AuthContext — no user by default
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

// Mock CartContext
jest.mock('../context/CartContext', () => {
    const React = require('react');
    const CartContext = React.createContext({
        cartItems: [],
        loading: false,
        getCartItemCount: jest.fn(() => 0)
    });
    return { CartContext, CartProvider: ({ children }) => children };
});

import Navbar from '../components/common/Navbar';
import { AuthContext } from '../context/AuthContext';
import { CartContext } from '../context/CartContext';

describe('Week 12 Day 2 - Redux Toolkit Core (Navbar Component Tests)', () => {

    test('Week12_Day2__test1_navbar_renders_marketplace_brand', () => {
        render(
            <MemoryRouter>
                <Navbar />
            </MemoryRouter>
        );
        expect(screen.getByText(/MarketPlace/i)).toBeInTheDocument();
    });

    test('Week12_Day2__test2_navbar_renders_home_link', () => {
        render(
            <MemoryRouter>
                <Navbar />
            </MemoryRouter>
        );
        expect(screen.getByRole('link', { name: /Home/i })).toBeInTheDocument();
    });

    test('Week12_Day2__test3_navbar_renders_shop_link', () => {
        render(
            <MemoryRouter>
                <Navbar />
            </MemoryRouter>
        );
        expect(screen.getByRole('link', { name: /Shop/i })).toBeInTheDocument();
    });

    test('Week12_Day2__test4_navbar_shows_customer_links_when_user_is_customer', () => {
        const customerAuth = {
            user: { id: 1, firstName: 'John', role: 2 },
            login: jest.fn(),
            logout: jest.fn(),
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true),
            loading: false
        };
        const cartValue = {
            cartItems: [],
            getCartItemCount: jest.fn(() => 0)
        };
        render(
            <AuthContext.Provider value={customerAuth}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter>
                        <Navbar />
                    </MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText(/Wishlist/i)).toBeInTheDocument();
        expect(screen.getByText(/Cart/i)).toBeInTheDocument();
        expect(screen.getByText(/Orders/i)).toBeInTheDocument();
    });

    test('Week12_Day2__test5_navbar_shows_admin_panel_link_when_user_is_admin', () => {
        const adminAuth = {
            user: { id: 1, firstName: 'Admin', role: 0 },
            login: jest.fn(),
            logout: jest.fn(),
            isAdmin: jest.fn(() => true),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => false),
            loading: false
        };
        const cartValue = {
            cartItems: [],
            getCartItemCount: jest.fn(() => 0)
        };
        render(
            <AuthContext.Provider value={adminAuth}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter>
                        <Navbar />
                    </MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText(/Admin Panel/i)).toBeInTheDocument();
    });

    test('Week12_Day2__test6_navbar_shows_seller_panel_link_when_user_is_seller', () => {
        const sellerAuth = {
            user: { id: 2, firstName: 'Seller', role: 1 },
            login: jest.fn(),
            logout: jest.fn(),
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => true),
            isCustomer: jest.fn(() => false),
            loading: false
        };
        const cartValue = {
            cartItems: [],
            getCartItemCount: jest.fn(() => 0)
        };
        render(
            <AuthContext.Provider value={sellerAuth}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter>
                        <Navbar />
                    </MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText(/Seller Panel/i)).toBeInTheDocument();
    });

    test('Week12_Day2__test7_navbar_hides_role_links_when_user_is_null', () => {
        render(
            <MemoryRouter>
                <Navbar />
            </MemoryRouter>
        );
        // When user is null, customer/admin/seller specific links should NOT be present
        expect(screen.queryByText(/Wishlist/i)).not.toBeInTheDocument();
        expect(screen.queryByText(/Admin Panel/i)).not.toBeInTheDocument();
        expect(screen.queryByText(/Seller Panel/i)).not.toBeInTheDocument();
    });

});
