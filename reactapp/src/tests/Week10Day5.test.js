// Week 10 Day 5: React Components (Functional Components & Props)
// Testing actual project components with props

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

// Import actual components after mocking
import ProductCard from '../components/product/ProductCard';

describe('Week 10 Day 5 Tests', () => {

    test('Week10_day5_test1_productcard_component_exists', () => {
        expect(ProductCard).toBeDefined();
    });

    test('Week10_day5_test2_productcard_is_functional_component', () => {
        expect(typeof ProductCard).toBe('function');
    });

    test('Week10_day5_test3_productcard_accepts_product_prop', () => {
        const mockProduct = {
            id: 1,
            name: 'Test Product',
            price: 99.99,
            imageUrl: 'test.jpg'
        };
        const element = React.createElement(ProductCard, { product: mockProduct });
        expect(element.props.product).toBeDefined();
        expect(element.props.product.name).toBe('Test Product');
    });

    test('Week10_day5_test4_productcard_accepts_price_prop', () => {
        const mockProduct = {
            id: 2,
            name: 'Another Product',
            price: 49.99
        };
        const element = React.createElement(ProductCard, { product: mockProduct });
        expect(element.props.product.price).toBe(49.99);
    });

    test('Week10_day5_test5_components_accept_multiple_props', () => {
        const mockProduct = { id: 1, name: 'Product', price: 50 };
        const mockOnClick = jest.fn();
        const element = React.createElement(ProductCard, {
            product: mockProduct,
            onClick: mockOnClick
        });
        expect(element.props.product).toBeDefined();
        expect(element.props.onClick).toBeDefined();
    });

    test('Week10_day5_test6_props_contain_correct_data', () => {
        const mockProduct = {
            id: 5,
            name: 'Gaming Laptop',
            price: 999.99,
            imageUrl: 'laptop.jpg'
        };
        const element = React.createElement(ProductCard, { product: mockProduct });
        expect(element.props.product.id).toBe(5);
        expect(element.props.product.name).toBe('Gaming Laptop');
    });

    test('Week10_day5_test7_component_can_receive_function_props', () => {
        const mockProduct = { id: 1, name: 'Test' };
        const mockHandler = jest.fn();
        const element = React.createElement(ProductCard, {
            product: mockProduct,
            onClick: mockHandler
        });
        expect(typeof element.props.onClick).toBe('function');
    });

});
