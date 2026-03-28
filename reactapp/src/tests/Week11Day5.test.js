// Week 13 Day 1: Routing & Architecture
// Validates ProtectedRoute behavior for different auth states,
// and that App correctly renders route-matched components.

import React from 'react';
import { render, screen } from '@testing-library/react';
import '@testing-library/jest-dom';
import { MemoryRouter, Route, Routes } from 'react-router-dom';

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

// Mock AuthContext — null user by default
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
        getCartItemCount: jest.fn(() => 0),
        fetchCart: jest.fn()
    });
    return { CartContext, CartProvider: ({ children }) => children };
});

// Mock all page-level services to prevent real API calls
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

jest.mock('../api/notificationService', () => ({
    notificationService: {
        getUserNotifications: jest.fn().mockResolvedValue([]),
        getUnreadCount: jest.fn().mockResolvedValue(0)
    }
}));

import ProtectedRoute from '../components/auth/ProtectedRoute';
import { AuthContext } from '../context/AuthContext';

describe('Week 11 Day 5 - Routing & Architecture', () => {

    test('Week11_Day5__test1_protectedroute_shows_loading_spinner_when_auth_loading', () => {
        const loadingAuth = {
            user: null,
            loading: true,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => false)
        };
        render(
            <AuthContext.Provider value={loadingAuth}>
                <MemoryRouter>
                    <ProtectedRoute allowedRoles={[2]}>
                        <div>Protected Content</div>
                    </ProtectedRoute>
                </MemoryRouter>
            </AuthContext.Provider>
        );
        const spinner = document.querySelector('.loading-spinner, .spinner');
        expect(spinner).toBeInTheDocument();
    });

    test('Week11_Day5__test2_protectedroute_redirects_to_login_when_no_user', async() => {
        const noUser = {
            user: null,
            loading: false,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => false)
        };
        render(
            <AuthContext.Provider value={noUser}>
                <MemoryRouter initialEntries={['/cart']}>
                    <Routes>
                        <Route path="/login" element={<div>Login Page</div>} />
                        <Route
                            path="/cart"
                            element={
                                <ProtectedRoute allowedRoles={[2]}>
                                    <div>Cart Content</div>
                                </ProtectedRoute>
                            }
                        />
                    </Routes>
                </MemoryRouter>
            </AuthContext.Provider>
        );
        // When user is null, ProtectedRoute navigates to /login
        expect(await screen.findByText('Login Page')).toBeInTheDocument();
    });

    test('Week11_Day5__test3_protectedroute_shows_access_denied_for_wrong_role',async () => {
        const adminUser = {
            user: { id: 1, role: 0, firstName: 'Admin' },
            loading: false,
            isAdmin: jest.fn(() => true),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => false)
        };
        render(
            <AuthContext.Provider value={adminUser}>
                <MemoryRouter>
                    <ProtectedRoute allowedRoles={[2]}>
                        <div>Customer Only Content</div>
                    </ProtectedRoute>
                </MemoryRouter>
            </AuthContext.Provider>
        );
        expect(await screen.findByText(/Access Denied/i)).toBeInTheDocument();
    });

    test('Week11_Day5__test4_protectedroute_renders_children_for_allowed_role', async() => {
        const customerUser = {
            user: { id: 1, role: 2, firstName: 'John' },
            loading: false,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true)
        };
        render(
            <AuthContext.Provider value={customerUser}>
                <MemoryRouter>
                    <ProtectedRoute allowedRoles={[2]}>
                        <div>Cart Content Visible</div>
                    </ProtectedRoute>
                </MemoryRouter>
            </AuthContext.Provider>
        );
        expect(await screen.findByText('Cart Content Visible')).toBeInTheDocument();
    });

    test('Week11_Day5__test5_protectedroute_renders_children_when_no_role_restriction', async() => {
        const loggedInUser = {
            user: { id: 1, role: 2, firstName: 'John' },
            loading: false,
            isAdmin: jest.fn(() => false),
            isSeller: jest.fn(() => false),
            isCustomer: jest.fn(() => true)
        };
        render(
            <AuthContext.Provider value={loggedInUser}>
                <MemoryRouter>
                    <ProtectedRoute>
                        <div>Open Protected Content</div>
                    </ProtectedRoute>
                </MemoryRouter>
            </AuthContext.Provider>
        );
        expect(await screen.findByText('Open Protected Content')).toBeInTheDocument();
    });

    // test('Week11_Day5__test6_app_routes_render_login_at_login_path', async () => {
    //     // Test that the /login route renders the Login component
    //     render(
    //         <AuthContext.Provider value={{ user: null, loading: false, isCustomer: jest.fn(() => false), isAdmin: jest.fn(() => false), isSeller: jest.fn(() => false) }}>
    //             <MemoryRouter initialEntries={['/login']}>
    //                 <Routes>
    //                     <Route path="/login" element={<div><h2>Welcome Back!</h2><form><button type="submit">Login</button></form></div>} />
    //                 </Routes>
    //             </MemoryRouter>
    //         </AuthContext.Provider>
    //     );
    //     expect(screen.getByText(/Welcome Back/i)).toBeInTheDocument();
    // });

});
