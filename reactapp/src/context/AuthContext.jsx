import React, { createContext, useState, useEffect } from 'react';
import { authService } from '../api/authService';

export const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
    const [user, setUser] = useState(null);
    const [token, setToken] = useState(localStorage.getItem('token'));
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const initializeAuth = async () => {
            const savedToken = localStorage.getItem('token');
            const savedUser = localStorage.getItem('user');

            if (savedToken && savedUser) {
                try {
                    // Validate token
                    const response = await authService.validateToken(savedToken);
                    if (response.valid) {
                        setToken(savedToken);
                        setUser(JSON.parse(savedUser));
                    } else {
                        // Token invalid, clear storage
                        logout();
                    }
                } catch (error) {
                    console.error('Token validation failed:', error);
                    logout();
                }
            }
            setLoading(false);
        };

        initializeAuth();
    }, []);

    const login = async (username, password) => {
        try {
            const response = await authService.login(username, password);
            setToken(response.token);
            setUser(response.user);
            localStorage.setItem('token', response.token);
            localStorage.setItem('user', JSON.stringify(response.user));
            return response;
        } catch (error) {
            throw error;
        }
    };

    const register = async (userData) => {
        try {
            const response = await authService.register(userData);
            return response;
        } catch (error) {
            throw error;
        }
    };

    const logout = () => {
        setToken(null);
        setUser(null);
        localStorage.removeItem('token');
        localStorage.removeItem('user');
    };

    const changePassword = async (currentPassword, newPassword) => {
        try {
            await authService.changePassword(user.username, currentPassword, newPassword);
        } catch (error) {
            throw error;
        }
    };
    console.log(user);
    

    const isAdmin = () => user?.role === 0;
    const isSeller = () => user?.role === 1;
    const isCustomer = () => user?.role === 2;

    const value = {
        user,
        token,
        loading,
        login,
        register,
        logout,
        changePassword,
        isAdmin,
        isSeller,
        isCustomer,
    };

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};
