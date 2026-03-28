// Week 13 Day 5: Forms, Validation & Authentication
// Validates Login and Register form validation behavior, controlled inputs,
// role selection, and auth flow UI feedback.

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

// Mock react-toastify — we will verify toast calls
const mockToast = {
    success: jest.fn(),
    error: jest.fn(),
    info: jest.fn()
};
jest.mock('react-toastify', () => ({
    toast: mockToast,
    ToastContainer: () => null
}));

// Mock AuthContext with controllable login/register
const mockLogin = jest.fn();
const mockRegister = jest.fn();

jest.mock('../context/AuthContext', () => {
    const React = require('react');
    const AuthContext = React.createContext({
        user: null,
        login: mockLogin,
        logout: jest.fn(),
        register: mockRegister,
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

import Login from '../components/auth/Login';
import Register from '../components/auth/Register';
import { AuthContext } from '../context/AuthContext';

describe('Week 12 Day 4 - Forms, Validation & Authentication', () => {

    beforeEach(() => {
        jest.clearAllMocks();
    });

    test('Week12_Day4__test1_login_renders_register_link_for_new_users', () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        expect(screen.getByText(/Register here/i)).toBeInTheDocument();
    });

    test('Week12_Day4__test2_login_username_and_password_are_required_inputs', () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        const usernameInput = screen.getByPlaceholderText(/Enter your username/i);
        const passwordInput = screen.getByPlaceholderText(/Enter your password/i);
        expect(usernameInput).toHaveAttribute('required');
        expect(passwordInput).toHaveAttribute('required');
    });

    test('Week12_Day4__test3_login_password_input_has_type_password', () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        const passwordInput = screen.getByPlaceholderText(/Enter your password/i);
        expect(passwordInput).toHaveAttribute('type', 'password');
    });

    test('Week12_Day4__test4_login_button_shows_logging_in_when_loading', async () => {
        // Simulate a slow login to see loading state
        const slowLogin = jest.fn(() => new Promise(() => {})); // never resolves
        const authWithSlowLogin = {
            user: null,
            login: slowLogin,
            logout: jest.fn(),
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => false),
            loading: false
        };
        render(
            <AuthContext.Provider value={authWithSlowLogin}>
                <MemoryRouter><Login /></MemoryRouter>
            </AuthContext.Provider>
        );
        const usernameInput = screen.getByPlaceholderText(/Enter your username/i);
        const passwordInput = screen.getByPlaceholderText(/Enter your password/i);
        fireEvent.change(usernameInput, { target: { value: 'testuser' } });
        fireEvent.change(passwordInput, { target: { value: 'testpass' } });
        fireEvent.submit(screen.getByRole('button', { name: /Login/i }).closest('form'));
        await waitFor(() => {
            expect(screen.getByText(/Logging in/i)).toBeInTheDocument();
        });
    });

    test('Week12_Day4__test5_register_has_role_selection_dropdown', () => {
        render(<MemoryRouter><Register /></MemoryRouter>);
        const roleSelect = document.querySelector('select[name="role"]');
        expect(roleSelect).toBeInTheDocument();
        // Should have Customer and Seller options
        expect(screen.getByRole('option', { name: /Customer/i })).toBeInTheDocument();
        expect(screen.getByRole('option', { name: /Seller/i })).toBeInTheDocument();
    });

    test('Week12_Day4__test6_register_has_login_link_for_existing_users', () => {
        render(<MemoryRouter><Register /></MemoryRouter>);
        expect(screen.getByText(/Login here/i)).toBeInTheDocument();
    });

    test('Week12_Day4__test7_register_password_inputs_have_type_password', () => {
        render(<MemoryRouter><Register /></MemoryRouter>);
        const passwordInputs = document.querySelectorAll('input[type="password"]');
        // Should have password and confirm password fields
        expect(passwordInputs.length).toBeGreaterThanOrEqual(2);
    });

});
