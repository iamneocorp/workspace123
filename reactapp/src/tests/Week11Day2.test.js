// Week 12 Day 3: Forms & Component Communication
// Validates Login and Register form rendering: labels, inputs, buttons,
// and controlled input behavior via fireEvent.

import React from 'react';
import { render, screen, fireEvent } from '@testing-library/react';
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

// Mock AuthContext
jest.mock('../context/AuthContext', () => {
    const React = require('react');
    const AuthContext = React.createContext({
        user: null,
        login: jest.fn(),
        logout: jest.fn(),
        register: jest.fn(),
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

describe('Week 11 Day 2 - Forms & Component Communication', () => {

    test('Week11_Day2__test1_login_renders_welcome_back_heading', async () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        expect(await screen.findByText(/Welcome Back/i)).toBeInTheDocument();
    });

    test('Week11_Day2__test2_login_renders_username_label', async () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        expect(await screen.getByText('Username')).toBeInTheDocument();
    });

    test('Week11_Day2__test3_login_renders_password_label', async () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        expect(await screen.getByText('Password')).toBeInTheDocument();
    });

    test('Week11_Day2__test4_login_renders_submit_button', async () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        expect(await screen.getByRole('button', { name: /Login/i })).toBeInTheDocument();
    });

    test('Week11_Day2__test5_login_username_input_is_controlled', async () => {
        render(<MemoryRouter><Login /></MemoryRouter>);
        const usernameInput = await screen.getByPlaceholderText(/Enter your username/i);
        fireEvent.change(usernameInput, { target: { value: 'testuser' } });
        expect(usernameInput.value).toBe('testuser');
    });

    test('Week11_Day2__test6_register_renders_create_account_heading',async () => {
        render(<MemoryRouter><Register /></MemoryRouter>);
        // expect(await screen.getAllByText(/Create Account/i)).toBeInTheDocument();
        expect(screen.getAllByText(/Create Account/i).length).toBeGreaterThan(0);
    });

    test('Week11_Day2__test7_register_renders_required_form_fields', async () => {
        render(<MemoryRouter><Register /></MemoryRouter>);
        expect(await screen.getByPlaceholderText('John')).toBeInTheDocument();   // First Name
        expect(await screen.getByPlaceholderText('johndoe')).toBeInTheDocument(); // Username
        expect(await screen.getByPlaceholderText('john@example.com')).toBeInTheDocument(); // Email
    });

});
