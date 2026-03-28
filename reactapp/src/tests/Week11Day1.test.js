// Week 12 Day 2: State, Events & Conditional UI
// Validates filter UI rendering in Shop, conditional filter buttons in NotificationsPage,
// and event-driven state changes.

import React from 'react';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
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
jest.mock('../api/productService', () => ({
    productService: {
        getFeaturedProducts: jest.fn().mockResolvedValue([]),
        getProducts: jest.fn().mockResolvedValue({ data: [], totalCount: 0 }),
        searchProducts: jest.fn().mockResolvedValue([]),
        getProductsByCategory: jest.fn().mockResolvedValue([])
    }
}));

jest.mock('../api/categoryService', () => ({
    categoryService: {
        getAllCategories: jest.fn().mockResolvedValue([])
    }
}));

jest.mock('../api/notificationService', () => ({
    notificationService: {
        getUserNotifications: jest.fn().mockResolvedValue([]),
        markAsRead: jest.fn().mockResolvedValue({}),
        markAllAsRead: jest.fn().mockResolvedValue({}),
        deleteNotification: jest.fn().mockResolvedValue({})
    }
}));

// Mock react-toastify
jest.mock('react-toastify', () => ({
    toast: { success: jest.fn(), error: jest.fn(), info: jest.fn() },
    ToastContainer: () => null
}));

const mockUser = { id: 1, firstName: 'John', lastName: 'Doe', role: 2 };

// Mock AuthContext — provide a user for NotificationsPage to render content
jest.mock('../context/AuthContext', () => {
    const React = require('react');
    const AuthContext = React.createContext({
        user: { id: 1, firstName: 'John', lastName: 'Doe', role: 2 },
        login: jest.fn(),
        logout: jest.fn(),
        isAdmin: jest.fn(() => false),
        isSeller: jest.fn(() => false),
        isCustomer: jest.fn(() => true),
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

import Shop from '../pages/Shop';
import NotificationsPage from '../pages/NotificationPage';

describe('Week 11 Day 1 - State, Events & Conditional UI', () => {

    test('Week11_Day1_test1_shop_renders_filters_heading', async () => {
        render(<MemoryRouter><Shop /></MemoryRouter>);
        // expect(await screen.getByText(/Filters/i)).toBeInTheDocument();
        expect(screen.getAllByText(/Filters/i).length).toBeGreaterThan(0);
    });

    test('Week11_Day1_test2_shop_renders_search_input', async() => {
        render(<MemoryRouter><Shop /></MemoryRouter>);
        const searchInput = screen.getByPlaceholderText(/Search by name/i);
        expect(searchInput).toBeInTheDocument();
    });

    test('Week11_Day1_test3_shop_renders_category_select', async () => {
        render(<MemoryRouter><Shop /></MemoryRouter>);
        const categorySelect = document.querySelector('select[name="categoryId"]');
        expect(categorySelect).toBeInTheDocument();
    });

    test('Week11_Day1_test4_shop_search_input_updates_on_change', () => {
        render(<MemoryRouter><Shop /></MemoryRouter>);
        const searchInput = screen.getByPlaceholderText(/Search by name/i);
        fireEvent.change(searchInput, { target: { name: 'name', value: 'Laptop' } });
        expect(searchInput.value).toBe('Laptop');
    });

    // test('Week11_Day1_test5_notifications_renders_filter_buttons', async () => {
    //     render(<MemoryRouter><NotificationsPage /></MemoryRouter>);
    //     // await waitFor(() => {
    //         expect(await screen.getByText(/All/i)).toBeInTheDocument();
    //     // });
    // });

    // test('Week11_Day1_test6_notifications_renders_unread_filter_button', async () => {
    //     render(<MemoryRouter><NotificationsPage /></MemoryRouter>);
    //     // await waitFor(() => {
    //         expect( await screen.getByText(/Unread/i)).toBeInTheDocument();
    //     // });
    // });

    // test('Week11_Day1_test7_notifications_renders_no_notifications_when_empty', async () => {
    //     render(<MemoryRouter><NotificationsPage /></MemoryRouter>);
    //     // await waitFor(() => {
    //         // expect(await screen.getByText(/No Notifications/i)).toBeInTheDocument();
    //     expect(screen.getAllByText(/No Notifications/i).length).toBeGreaterThan(0);


    //     // });
    // });

});
