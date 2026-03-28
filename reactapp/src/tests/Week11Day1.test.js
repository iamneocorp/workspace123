// Week 11 Day 1: State, Events Handling & Conditional Rendering
// Testing actual reactapp implementation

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

// Import actual components that use state and events
import Shop from '../pages/Shop';
import NotificationsPage from '../pages/NotificationPage';

describe('Week 11 Day 1 Tests', () => {

    test('Week11_day1_test1_shop_page_has_products_state', () => {
        const shopCode = Shop.toString();
        expect(shopCode).toContain('useState');
        expect(shopCode).toContain('products');
    });

    test('Week11_day1_test2_shop_page_has_loading_state', () => {
        const shopCode = Shop.toString();
        expect(shopCode).toContain('loading');
        expect(shopCode).toContain('setLoading');
    });

    test('Week11_day1_test3_shop_page_has_filters_state', () => {
        const shopCode = Shop.toString();
        expect(shopCode).toContain('filters');
        expect(shopCode).toContain('setFilters');
    });

    test('Week11_day1_test4_shop_page_has_click_handlers', () => {
        const shopCode = Shop.toString();
        expect(shopCode).toContain('onClick');
    });

    test('Week11_day1_test5_notifications_page_has_filter_state', () => {
        const notifCode = NotificationsPage.toString();
        expect(notifCode).toContain('filter');
        expect(notifCode).toContain('setFilter');
    });

    test('Week11_day1_test6_notifications_page_uses_conditional_rendering', () => {
        const notifCode = NotificationsPage.toString();
        expect(notifCode).toContain('?') || expect(notifCode).toContain('&&');
    });

    test('Week11_day1_test7_shop_page_uses_useeffect', () => {
        const shopCode = Shop.toString();
        expect(shopCode).toContain('useEffect');
    });

});
