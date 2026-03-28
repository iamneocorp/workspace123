import React, { useContext } from 'react';
import { useNavigate } from 'react-router-dom';
import { CartContext } from '../context/CartContext';
import { AuthContext } from '../context/AuthContext';
import './CartPage.css';

const CartPage = () => {
    const navigate = useNavigate();
    const { user } = useContext(AuthContext);
    const {
        cartItems,
        loading,
        removeFromCart,
        updateQuantity,
        clearCart,
        getCartTotal,
    } = useContext(CartContext);

    if (!user) {
        return (
            <div className="cart-page">
                <div className="empty-cart glass">
                    <h2>Please Login</h2>
                    <p>You need to login to view your cart</p>
                    <button onClick={() => navigate('/login')} className="btn btn-primary">
                        Go to Login
                    </button>
                </div>
            </div>
        );
    }

    if (loading) {
        return (
            <div className="loading-spinner">
                <div className="spinner"></div>
            </div>
        );
    }

    if (!cartItems || cartItems.length === 0) {
        return (
            <div className="cart-page">
                <div className="empty-cart glass">
                    <div className="empty-cart-icon">🛒</div>
                    <h2>Your Cart is Empty</h2>
                    <p>Looks like you haven't added anything to your cart yet</p>
                    <button onClick={() => navigate('/shop')} className="btn btn-primary btn-large">
                        Start Shopping
                    </button>
                </div>
            </div>
        );
    }

    const handleQuantityChange = async (item, newQuantity) => {
        if (newQuantity < 1) return;

        try {
            await updateQuantity(item.productId, newQuantity);
        } catch (error) {
            console.error('Failed to update quantity:', error);
        }
    };

    const handleRemove = async (item) => {
        try {
            await removeFromCart(item.productId);
        } catch (error) {
            console.error('Failed to remove item:', error);
        }
    };

    const handleClearCart = async () => {
        if (window.confirm('Are you sure you want to clear your cart?')) {
            try {
                await clearCart();
            } catch (error) {
                console.error('Failed to clear cart:', error);
            }
        }
    };

    const subtotal = cartItems.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    const tax = subtotal * 0.1; // 10% tax
    const shipping = subtotal > 50 ? 0 : 5; // Free shipping over $50
    const total = subtotal + tax + shipping;

    return (
        <div className="cart-page">
            <div className="cart-container">
                {/* Cart Header */}
                <div className="cart-header glass">
                    <h1>🛒 Shopping Cart</h1>
                    <div className="cart-actions">
                        <button onClick={handleClearCart} className="btn btn-danger">
                            Clear Cart
                        </button>
                    </div>
                </div>

                <div className="cart-content">
                    {/* Cart Items */}
                    <div className="cart-items-section glass">
                        <div className="cart-items">
                            {cartItems.map((item) => (
                                <div key={item.id} className="cart-item">
                                    <div className="item-image">
                                        {item.product?.imageUrl ? (
                                            <img src={item.product.imageUrl} alt={item.product.name} />
                                        ) : (
                                            <div className="item-placeholder">📦</div>
                                        )}
                                    </div>

                                    <div className="item-details">
                                        <h3 className="item-name">{item.product?.name || 'Product'}</h3>
                                        <p className="item-price">${item.price.toFixed(2)} each</p>
                                        {item.product?.stockQuantity !== undefined && (
                                            <p className="item-stock">
                                                {item.product.stockQuantity > 0
                                                    ? `${item.product.stockQuantity} in stock`
                                                    : 'Out of stock'}
                                            </p>
                                        )}
                                    </div>

                                    <div className="item-quantity">
                                        <button
                                            className="quantity-btn"
                                            onClick={() => handleQuantityChange(item, item.quantity - 1)}
                                            disabled={item.quantity <= 1}
                                        >
                                            −
                                        </button>
                                        <input
                                            type="number"
                                            className="quantity-input"
                                            value={item.quantity}
                                            onChange={(e) => {
                                                const val = parseInt(e.target.value) || 1;
                                                handleQuantityChange(item, val);
                                            }}
                                            min="1"
                                        />
                                        <button
                                            className="quantity-btn"
                                            onClick={() => handleQuantityChange(item, item.quantity + 1)}
                                        >
                                            +
                                        </button>
                                    </div>

                                    <div className="item-total">
                                        <p className="item-total-price">
                                            ${(item.price * item.quantity).toFixed(2)}
                                        </p>
                                        <button
                                            className="btn-remove"
                                            onClick={() => handleRemove(item)}
                                            title="Remove item"
                                        >
                                            🗑️ Remove
                                        </button>
                                    </div>
                                </div>
                            ))}
                        </div>
                    </div>

                    {/* Cart Summary */}
                    <div className="cart-summary glass">
                        <h2>Order Summary</h2>

                        <div className="summary-row">
                            <span>Subtotal:</span>
                            <span>${subtotal.toFixed(2)}</span>
                        </div>

                        <div className="summary-row">
                            <span>Tax (10%):</span>
                            <span>${tax.toFixed(2)}</span>
                        </div>

                        <div className="summary-row">
                            <span>Shipping:</span>
                            <span>
                                {shipping === 0 ? (
                                    <span className="free-shipping">FREE ✓</span>
                                ) : (
                                    `$${shipping.toFixed(2)}`
                                )}
                            </span>
                        </div>

                        {subtotal < 50 && subtotal > 0 && (
                            <div className="shipping-notice">
                                <p>💡 Add ${(50 - subtotal).toFixed(2)} more for free shipping!</p>
                            </div>
                        )}

                        <div className="summary-divider"></div>

                        <div className="summary-row summary-total">
                            <span>Total:</span>
                            <span className="total-amount">${total.toFixed(2)}</span>
                        </div>

                        <button
                            onClick={() => navigate('/checkout')}
                            className="btn btn-primary btn-block btn-large"
                        >
                            Proceed to Checkout
                        </button>

                        <button
                            onClick={() => navigate('/shop')}
                            className="btn btn-secondary btn-block"
                        >
                            Continue Shopping
                        </button>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default CartPage;
