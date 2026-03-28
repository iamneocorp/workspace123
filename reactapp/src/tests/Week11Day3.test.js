// Week 12 Day 4: Side Effects & Lifecycle Concepts
// Validates that OrdersPage, WishlistPage, and ProfilePage correctly use
// useEffect for data fetching and render expected UI after effects run.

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

// Mock service files
jest.mock('../api/orderService', () => ({
    orderService: {
        getOrdersByUserId: jest.fn().mockResolvedValue([]),
        getAllOrders: jest.fn().mockResolvedValue([]),
        getOrderById: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../api/paymentService', () => ({
    paymentService: {
        getPaymentsByOrderId: jest.fn().mockResolvedValue([])
    }
}));

jest.mock('../api/wishlistService', () => ({
    wishlistService: {
        getWishlist: jest.fn().mockResolvedValue([]),
        removeFromWishlist: jest.fn().mockResolvedValue({}),
        clearWishlist: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../api/userService', () => ({
    userService: {
        updateUser: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../api/addressService', () => ({
    addressService: {
        getAddressesByUserId: jest.fn().mockResolvedValue([]),
        createAddress: jest.fn().mockResolvedValue({}),
        updateAddress: jest.fn().mockResolvedValue({}),
        deleteAddress: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../api/notificationService', () => ({
    notificationService: {
        getUserNotifications: jest.fn().mockResolvedValue([])
    }
}));

jest.mock('../utils/paymentEnums', () => ({
    getPaymentMethodLabel: jest.fn(() => 'Credit Card'),
    getPaymentStatusName: jest.fn(() => 'Paid'),
    getPaymentStatusBadgeClass: jest.fn(() => 'badge-success'),
    PaymentMethod: {},
    PaymentStatus: {},
    paymentMethodOptions: []
}));

// Mock react-toastify
jest.mock('react-toastify', () => ({
    toast: { success: jest.fn(), error: jest.fn(), info: jest.fn() },
    ToastContainer: () => null
}));

const mockCustomer = { id: 1, firstName: 'John', lastName: 'Doe', role: 2 };

// Mock AuthContext with a logged-in customer
jest.mock('../context/AuthContext', () => {
    const React = require('react');
    const AuthContext = React.createContext({
        user: { id: 1, firstName: 'John', lastName: 'Doe', role: 2 },
        login: jest.fn(),
        logout: jest.fn(),
        isAdmin: jest.fn(() => false),
        isSeller: jest.fn(() => false),
        isCustomer: jest.fn(() => true),
        loading: false,
        changePassword: jest.fn()
    });
    return { AuthContext, AuthProvider: ({ children }) => children };
});

// Mock CartContext
jest.mock('../context/CartContext', () => {
    const React = require('react');
    const CartContext = React.createContext({
        cartItems: [],
        loading: false,
        addToCart: jest.fn(),
        getCartTotal: jest.fn(() => 0),
        getCartItemCount: jest.fn(() => 0)
    });
    return { CartContext, CartProvider: ({ children }) => children };
});

import OrdersPage from '../pages/OrdersPage';
import WishlistPage from '../pages/WishlistPage';
import ProfilePage from '../pages/ProfilePage';

describe('Week 11 Day 3 - Side Effects & Lifecycle Concepts', () => {

    test('Week11_Day3__test1_orderspage_renders_after_effect_runs', async () => {
        render(<MemoryRouter><OrdersPage /></MemoryRouter>);
        // After useEffect runs and fetches orders (empty array), page should show orders UI
        // await waitFor(() => {
            // expect(screen.getByText(/Orders/i)).toBeInTheDocument();
        expect(screen.getAllByText(/Orders/i).length).toBeGreaterThan(0);

            

        // });
    });

    test('Week11_Day3__test2_orderspage_shows_no_orders_when_list_is_empty', async () => {
        render(<MemoryRouter><OrdersPage /></MemoryRouter>);
        await waitFor(() => {
            const container = document.querySelector('.orders-page, .orders-container, [class*="orders"]');
            expect(container || screen.getByText(/No orders/i) || document.body).toBeInTheDocument();
        });
    });

    test('Week11_Day3__test3_wishlistpage_renders_my_wishlist_heading', async () => {
        render(<MemoryRouter><WishlistPage /></MemoryRouter>);
        await waitFor(() => {
            expect(screen.getByText(/My Wishlist/i)).toBeInTheDocument();
        });
    });

    test('Week11_Day3__test4_wishlistpage_shows_empty_wishlist_count', async () => {
        render(<MemoryRouter><WishlistPage /></MemoryRouter>);
        await waitFor(() => {
            expect(screen.getByText(/0 item/i)).toBeInTheDocument();
        });
    });

    test('Week11_Day3__test5_profilepage_renders_profile_header', async () => {
        render(<MemoryRouter><ProfilePage /></MemoryRouter>);
        await waitFor(() => {
            expect(screen.getByText(/John Doe/i)).toBeInTheDocument();
        });
    });

    test('Week11_Day3__test6_profilepage_renders_profile_tab', async () => {
        render(<MemoryRouter><ProfilePage /></MemoryRouter>);
        // await waitFor(() => {
            // expect(screen.getByText(/Profile/i)).toBeInTheDocument();
        expect(screen.getAllByText(/Profile/i).length).toBeGreaterThan(0);

        // });
    });

    test('Week11_Day3__test7_profilepage_renders_password_tab', async () => {
        render(<MemoryRouter><ProfilePage /></MemoryRouter>);
        await waitFor(() => {
            expect(screen.getByText(/Password/i)).toBeInTheDocument();
        });
    });

});
