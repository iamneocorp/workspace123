import React, { createContext, useState, useEffect, useContext } from 'react';
import { cartService } from '../api/cartService';
import { AuthContext } from './AuthContext';
import { toast } from 'react-toastify';

export const CartContext = createContext();

export const CartProvider = ({ children }) => {
    const { user, isCustomer } = useContext(AuthContext);
    const [cart, setCart] = useState(null);
    const [cartItems, setCartItems] = useState([]);
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        if (user && isCustomer()) {
            fetchCart();
        } else {
            // Clear cart for non-customers
            setCart(null);
            setCartItems([]);
        }
    }, [user]);

    const fetchCart = async () => {
        if (!user || !isCustomer()) return;

        try {
            setLoading(true);
            const response = await cartService.getCart(user.id);

            // Handle different response structures
            if (response.cart && response.items) {
                setCart(response.cart);
                setCartItems(response.items);
            } else if (Array.isArray(response)) {
                // If response is an array of items
                setCartItems(response);
                const total = response.reduce((sum, item) => sum + (item.price * item.quantity), 0);
                setCart({ totalAmount: total });
            } else {
                setCart(response);
                setCartItems(response.items || []);
            }
        } catch (error) {
            console.error('Failed to fetch cart:', error);
            // Initialize empty cart
            setCart({ totalAmount: 0 });
            setCartItems([]);
        } finally {
            setLoading(false);
        }
    };

    const addToCart = async (productId, quantity, price) => {
        if (!user || !isCustomer()) {
            toast.error('Only customers can add items to cart');
            return;
        }

        try {
            await cartService.addToCart({
                userId: user.id,
                productId,
                quantity,
                price,
            });
            await fetchCart();
            toast.success('Item added to cart');
        } catch (error) {
            const errorMsg = error.response?.data?.error || 'Failed to add item to cart';
            toast.error(errorMsg);
            throw error;
        }
    };

    const removeFromCart = async (productId) => {
        try {
            await cartService.removeFromCart(user.id, productId);
            await fetchCart();
            toast.success('Item removed from cart');
        } catch (error) {
            toast.error('Failed to remove item from cart');
            throw error;
        }
    };

    const updateQuantity = async (productId, quantity) => {
        if (quantity < 1) return;

        try {
            await cartService.updateQuantity({
                userId: user.id,
                productId,
                quantity,
            });
            await fetchCart();
        } catch (error) {
            toast.error('Failed to update quantity');
            throw error;
        }
    };

    const clearCart = async () => {
        try {
            await cartService.clearCart(user.id);
            await fetchCart();
            toast.success('Cart cleared');
        } catch (error) {
            toast.error('Failed to clear cart');
            throw error;
        }
    };

    const getCartItemCount = () => {
        return cartItems.reduce((total, item) => total + item.quantity, 0);
    };

    const getCartTotal = () => {
        return cart?.totalAmount || 0;
    };

    const value = {
        cart,
        cartItems,
        loading,
        addToCart,
        removeFromCart,
        updateQuantity,
        clearCart,
        fetchCart,
        getCartItemCount,
        getCartTotal,
    };

    return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
};
