// Week 11 Day 2: Forms Handling & Controlled Components
// Testing actual reactapp form implementation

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

// Import actual form components
import Login from '../components/auth/Login';
import Register from '../components/auth/Register';

describe('Week 11 Day 2 Tests', () => {

    test('Week11_day2_test1_login_has_username_state', () => {
        const loginCode = Login.toString();
        expect(loginCode).toContain('username');
        expect(loginCode).toContain('setUsername');
    });

    test('Week11_day2_test2_login_has_password_state', () => {
        const loginCode = Login.toString();
        expect(loginCode).toContain('password');
        expect(loginCode).toContain('setPassword');
    });

    test('Week11_day2_test3_login_has_submit_handler', () => {
        const loginCode = Login.toString();
        expect(loginCode).toContain('handleSubmit');
        expect(loginCode).toContain('preventDefault');
    });

    test('Week11_day2_test4_login_has_controlled_inputs', () => {
        const loginCode = Login.toString();
        expect(loginCode).toContain('value: username');
        expect(loginCode).toContain('onChange');
    });

    test('Week11_day2_test5_register_has_form_state', () => {
        const registerCode = Register.toString();
        expect(registerCode).toContain('useState');
    });

    test('Week11_day2_test6_register_has_onchange_handlers', () => {
        const registerCode = Register.toString();
        expect(registerCode).toContain('onChange');
    });

    test('Week11_day2_test7_login_has_onsubmit_handler', () => {
        const loginCode = Login.toString();
        expect(loginCode).toContain('onSubmit: handleSubmit');
    });

});
