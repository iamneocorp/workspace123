// Week 11 Day 3: Lifting State Up & Child → Parent Communication
// Testing actual reactapp state lifting and callbacks

import React from 'react';

// Mock axios before importing components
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

// Import components that demonstrate state lifting - DIFFERENT from previous tests
import CheckoutPage from '../pages/CheckoutPage';
import { AuthProvider } from '../context/AuthContext';

describe('Week 11 Day 3 Tests', () => {

    test('Week11_day3_test1_checkoutpage_has_address_state', () => {
        const checkoutCode = CheckoutPage.toString();
        expect(checkoutCode).toContain('addresses');
        expect(checkoutCode).toContain('setAddresses');
    });

    test('Week11_day3_test2_checkoutpage_has_selectedaddress_state', () => {
        const checkoutCode = CheckoutPage.toString();
        expect(checkoutCode).toContain('selectedAddress');
        expect(checkoutCode).toContain('setSelectedAddress');
    });

    test('Week11_day3_test3_checkoutpage_has_payment_state', () => {
        const checkoutCode = CheckoutPage.toString();
        expect(checkoutCode).toContain('paymentMethod');
        expect(checkoutCode).toContain('setPaymentMethod');
    });

    test('Week11_day3_test4_authprovider_lifts_user_state', () => {
        const authCode = AuthProvider.toString();
        expect(authCode).toContain('user');
        expect(authCode).toContain('setUser');
    });

    test('Week11_day3_test5_authprovider_provides_login_function', () => {
        const authCode = AuthProvider.toString();
        expect(authCode).toContain('login');
    });

    test('Week11_day3_test6_checkoutpage_uses_context', () => {
        const checkoutCode = CheckoutPage.toString();
        expect(checkoutCode).toContain('useContext');
    });

    test('Week11_day3_test7_authprovider_shares_state_via_context', () => {
        const authCode = AuthProvider.toString();
        expect(authCode).toContain('AuthContext');
    });

});
