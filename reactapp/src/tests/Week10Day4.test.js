// Week 10 Day 4: React Introduction, JSX Overview, First React App
// Testing actual project structure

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

// Import actual pages after mocking
import Home from '../pages/Home';
import Shop from '../pages/Shop';

describe('Week 10 Day 4 Tests', () => {

    test('Week10_day4_test1_home_component_exists', () => {
        expect(Home).toBeDefined();
    });

    test('Week10_day4_test2_home_is_functional_component', () => {
        expect(typeof Home).toBe('function');
    });

    test('Week10_day4_test3_shop_component_exists', () => {
        expect(Shop).toBeDefined();
    });

    test('Week10_day4_test4_shop_is_functional_component', () => {
        expect(typeof Shop).toBe('function');
    });

    test('Week10_day4_test5_react_create_element_works', () => {
        const element = React.createElement('div', { className: 'test' }, 'Hello');
        expect(element).toBeDefined();
        expect(element.type).toBe('div');
    });

    test('Week10_day4_test6_jsx_components_return_elements', () => {
        const homeElement = React.createElement(Home);
        const shopElement = React.createElement(Shop);
        expect(homeElement.type).toBe(Home);
        expect(shopElement.type).toBe(Shop);
    });

});
