// Week 11 Day 4: useState & useEffect (Side Effects)
// Testing actual reactapp useState and useEffect usage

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

// Import components that use useState and useEffect - DIFFERENT from previous tests
import OrdersPage from '../pages/OrdersPage';
import WishlistPage from '../pages/WishlistPage';
import ProfilePage from '../pages/ProfilePage';

describe('Week 11 Day 4 Tests', () => {

    test('Week11_day4_test1_orderspage_uses_usestate', () => {
        const ordersCode = OrdersPage.toString();
        expect(ordersCode).toContain('useState');
        expect(ordersCode).toContain('orders');
    });

    test('Week11_day4_test2_orderspage_uses_useeffect_for_fetching', () => {
        const ordersCode = OrdersPage.toString();
        expect(ordersCode).toContain('useEffect');
        expect(ordersCode).toContain('fetchOrders');
    });

    test('Week11_day4_test3_wishlistpage_has_wishlist_state', () => {
        const wishlistCode = WishlistPage.toString();
        expect(wishlistCode).toContain('wishlistItems');
        expect(wishlistCode).toContain('setWishlistItems');
    });

    test('Week11_day4_test4_wishlistpage_uses_useeffect', () => {
        const wishlistCode = WishlistPage.toString();
        expect(wishlistCode).toContain('useEffect');
    });

    test('Week11_day4_test5_profilepage_has_multiple_states', () => {
        const profileCode = ProfilePage.toString();
        expect(profileCode).toContain('profileForm');
        expect(profileCode).toContain('passwordForm');
    });

    test('Week11_day4_test6_profilepage_handles_loading_state', () => {
        const profileCode = ProfilePage.toString();
        expect(profileCode).toContain('loading');
        expect(profileCode).toContain('setLoading');
    });

    test('Week11_day4_test7_orderspage_has_selectedorder_state', () => {
        const ordersCode = OrdersPage.toString();
        expect(ordersCode).toContain('selectedOrder');
        expect(ordersCode).toContain('setSelectedOrder');
    });

});
