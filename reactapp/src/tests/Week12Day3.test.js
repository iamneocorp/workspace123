// Week 13 Day 4: Async State & Modern Data Patterns
// Validates async data fetching patterns: CartPage order summary totals,
// CheckoutPage form elements, and OrdersPage async fetch lifecycle.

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

// Mock react-toastify
jest.mock('react-toastify', () => ({
    toast: { success: jest.fn(), error: jest.fn(), info: jest.fn() },
    ToastContainer: () => null
}));

// Mock all services
jest.mock('../api/orderService', () => ({
    orderService: {
        getOrdersByUserId: jest.fn().mockResolvedValue([
            { id: 1, totalAmount: 150.00, status: 'PENDING', createdAt: '2024-01-01', orderItems: [] }
        ]),
        getAllOrders: jest.fn().mockResolvedValue([]),
        getOrderById: jest.fn().mockResolvedValue({ id: 1 }),
        createOrder: jest.fn().mockResolvedValue({ id: 1 })
    }
}));

jest.mock('../api/paymentService', () => ({
    paymentService: {
        getPaymentsByOrderId: jest.fn().mockResolvedValue([]),
        createPayment: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../api/addressService', () => ({
    addressService: {
        getAddressesByUserId: jest.fn().mockResolvedValue([
            { id: 1, streetAddress: '123 Main St', city: 'Boston', state: 'MA', postalCode: '02101', country: 'USA', isDefault: true }
        ]),
        createAddress: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../api/notificationService', () => ({
    notificationService: {
        getUserNotifications: jest.fn().mockResolvedValue([]),
        createNotification: jest.fn().mockResolvedValue({})
    }
}));

jest.mock('../utils/paymentEnums', () => ({
    getPaymentMethodLabel: jest.fn(() => 'Credit Card'),
    getPaymentStatusName: jest.fn(() => 'Paid'),
    getPaymentStatusBadgeClass: jest.fn(() => 'badge-success'),
    PaymentMethod: { CREDIT_CARD: 0 },
    PaymentStatus: {},
    paymentMethodOptions: [{ value: 0, label: 'Credit Card' }]
}));

// Mock AuthContext — logged-in customer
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

// Mock CartContext with items for checkout
jest.mock('../context/CartContext', () => {
    const React = require('react');
    const CartContext = React.createContext({
        cartItems: [
            { id: 1, productId: 101, product: { name: 'Laptop', stockQuantity: 5 }, price: 999.99, quantity: 1 }
        ],
        loading: false,
        addToCart: jest.fn(),
        removeFromCart: jest.fn(),
        updateQuantity: jest.fn(),
        clearCart: jest.fn(),
        getCartTotal: jest.fn(() => 999.99),
        getCartItemCount: jest.fn(() => 1),
        fetchCart: jest.fn()
    });
    return { CartContext, CartProvider: ({ children }) => children };
});

import CartPage from '../pages/CartPage';
import CheckoutPage from '../pages/CheckoutPage';
import OrdersPage from '../pages/OrdersPage';
import { AuthContext } from '../context/AuthContext';
import { CartContext } from '../context/CartContext';

const mockUser = { id: 1, firstName: 'John', lastName: 'Doe', role: 2 };
const cartItems = [
    { id: 1, productId: 101, product: { name: 'Laptop', imageUrl: null, stockQuantity: 5 }, price: 999.99, quantity: 2 }
];

describe('Week 12 Day 3 - Async State & Modern Data Patterns', () => {

    test('Week12_Day3__test1_cartpage_shows_subtotal_in_order_summary', () => {
        const authValue = {
            user: mockUser,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true),
            loading: false
        };
        const cartValue = {
            cartItems,
            loading: false,
            removeFromCart: jest.fn(),
            updateQuantity: jest.fn(),
            clearCart: jest.fn(),
            getCartTotal: jest.fn(() => 1999.98),
            getCartItemCount: jest.fn(() => 2)
        };
        render(
            <AuthContext.Provider value={authValue}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter><CartPage /></MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText(/Subtotal/i)).toBeInTheDocument();
    });

    test('Week12_Day3__test2_cartpage_shows_tax_in_order_summary', () => {
        const authValue = {
            user: mockUser,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true),
            loading: false
        };
        const cartValue = {
            cartItems,
            loading: false,
            removeFromCart: jest.fn(),
            updateQuantity: jest.fn(),
            clearCart: jest.fn(),
            getCartTotal: jest.fn(() => 1999.98),
            getCartItemCount: jest.fn(() => 2)
        };
        render(
            <AuthContext.Provider value={authValue}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter><CartPage /></MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText(/Tax/i)).toBeInTheDocument();
    });

    test('Week12_Day3__test3_cartpage_shows_proceed_to_checkout_button', () => {
        const authValue = {
            user: mockUser,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true),
            loading: false
        };
        const cartValue = {
            cartItems,
            loading: false,
            removeFromCart: jest.fn(),
            updateQuantity: jest.fn(),
            clearCart: jest.fn(),
            getCartTotal: jest.fn(() => 1999.98),
            getCartItemCount: jest.fn(() => 2)
        };
        render(
            <AuthContext.Provider value={authValue}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter><CartPage /></MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText(/Proceed to Checkout/i)).toBeInTheDocument();
    });

    test('Week12_Day3__test4_orderspage_fetches_and_renders_order_details', async () => {
        render(<MemoryRouter><OrdersPage /></MemoryRouter>);
        await waitFor(() => {
            // After async fetch, orders page renders — check for order status text or heading
            expect(screen.getByText(/Order/i)).toBeInTheDocument();
        });
    });

    test('Week12_Day3__test5_checkoutpage_renders_payment_method_label', async () => {
        render(<MemoryRouter><CheckoutPage /></MemoryRouter>);
        await waitFor(() => {
            expect(screen.getByText(/Payment Method/i)).toBeInTheDocument();
        });
    });

    test('Week12_Day3__test6_checkoutpage_renders_place_order_button', async () => {
        render(<MemoryRouter><CheckoutPage /></MemoryRouter>);
        await waitFor(() => {
            expect(screen.getByText(/Place Order/i)).toBeInTheDocument();
        });
    });

    test('Week12_Day3__test7_cartpage_shows_product_name_in_cart_items', () => {
        const authValue = {
            user: mockUser,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true),
            loading: false
        };
        const cartValue = {
            cartItems,
            loading: false,
            removeFromCart: jest.fn(),
            updateQuantity: jest.fn(),
            clearCart: jest.fn(),
            getCartTotal: jest.fn(() => 1999.98),
            getCartItemCount: jest.fn(() => 2)
        };
        render(
            <AuthContext.Provider value={authValue}>
                <CartContext.Provider value={cartValue}>
                    <MemoryRouter><CartPage /></MemoryRouter>
                </CartContext.Provider>
            </AuthContext.Provider>
        );
        expect(screen.getByText('Laptop')).toBeInTheDocument();
    });

});
