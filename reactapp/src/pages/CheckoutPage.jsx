import React, { useState, useContext, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { CartContext } from '../context/CartContext';
import { AuthContext } from '../context/AuthContext';
import { notificationService } from '../api/notificationService';
import { orderService } from '../api/orderService';
import { paymentService } from '../api/paymentService';
import { addressService } from '../api/addressService';
import { PaymentMethod, PaymentStatus, paymentMethodOptions } from '../utils/paymentEnums';
import { toast } from 'react-toastify';
import './CheckoutPage.css';

const CheckoutPage = () => {
    const navigate = useNavigate();
    const { user } = useContext(AuthContext);
    const { cartItems, getCartTotal, clearCart } = useContext(CartContext);

    const [addresses, setAddresses] = useState([]);
    const [selectedAddress, setSelectedAddress] = useState('');
    const [paymentMethod, setPaymentMethod] = useState(0); // 0 = CREDIT_CARD
    const [loading, setLoading] = useState(false);
    const [showAddressForm, setShowAddressForm] = useState(false);

    // New address form
    const [newAddress, setNewAddress] = useState({
        streetAddress: '',
        city: '',
        state: '',
        postalCode: '',
        country: '',
        isDefault: false,
    });

    useEffect(() => {
        if (user) {
            fetchAddresses();
        }
    }, [user]);

    useEffect(() => {
        if (!cartItems || cartItems.length === 0) {
            toast.info('Your cart is empty');
            navigate('/cart');
        }
    }, [cartItems]);

    const fetchAddresses = async () => {
        try {
            const data = await addressService.getAddressesByUserId(user.id);
            setAddresses(data);

            // Auto-select default address or first address
            const defaultAddr = data.find(addr => addr.isDefault);
            if (defaultAddr) {
                setSelectedAddress(defaultAddr.id.toString());
            } else if (data.length > 0) {
                setSelectedAddress(data[0].id.toString());
            }
        } catch (error) {
            console.error('Failed to fetch addresses:', error);
        }
    };

    const handleAddAddress = async (e) => {
        e.preventDefault();

        try {
            await addressService.createAddress({
                ...newAddress,
                userId: user.id,
                addressType: 1,
            });

            toast.success('Address added successfully');
            setShowAddressForm(false);
            setNewAddress({
                streetAddress: '',
                city: '',
                state: '',
                postalCode: '',
                country: '',
                isDefault: false,
            });
            fetchAddresses();
        } catch (error) {
            toast.error('Failed to add address');
        }
    };

    const handlePlaceOrder = async () => {
        if (!selectedAddress) {
            toast.error('Please select a delivery address');
            return;
        }

        setLoading(true);

        try {
            // Calculate totals
            const subtotal = cartItems.reduce((sum, item) => sum + (item.price * item.quantity), 0);
            const tax = subtotal * 0.1;
            const shipping = subtotal > 50 ? 0 : 5;
            const total = subtotal + tax + shipping;

            // Get selected address
            const address = addresses.find(addr => addr.id.toString() === selectedAddress);
            const shippingAddress = address
                ? `${address.streetAddress}, ${address.city}, ${address.state} ${address.postalCode}, ${address.country}`
                : 'No address';

            // Prepare order items
            const items = cartItems.map(item => ({
                productId: item.productId,
                quantity: item.quantity,
                price: item.price,
            }));

            // Create order
            const order = await orderService.createOrder({
                userId: user.id,
                totalAmount: total,
                shippingAddress,
                items,
            });

            toast.success('Order created successfully!');

            // Create notification for customer
            try {
                await notificationService.createNotification({
                    userId: user.id,
                    type: 'ORDER',
                    title: 'Order Placed Successfully',
                    message: `Your order #${order.id} has been placed successfully! Total: $${total.toFixed(2)}`,
                    isRead: false
                });
            } catch (notifError) {
                console.error('Failed to create customer notification:', notifError);
            }

            // Create notifications for sellers
            try {
                // Get unique seller IDs from items
                const sellerIds = [...new Set(items.map(item => item.product?.sellerId).filter(Boolean))];

                for (const sellerId of sellerIds) {
                    const sellerItems = items.filter(item => item.product?.sellerId === sellerId);
                    const itemNames = sellerItems.map(item => item.product?.name).join(', ');

                    await notificationService.createNotification({
                        userId: sellerId,
                        type: 'ORDER',
                        title: 'New Order Received',
                        message: `New order #${order.id}! Products: ${itemNames}`,
                        isRead: false
                    });
                }
            } catch (notifError) {
                console.error('Failed to create seller notifications:', notifError);
            }

            // Process payment
            try {
                // Generate unique transaction reference
                const transactionReference = `TXN-${Date.now()}-${order.id}-${Math.random().toString(36).substring(2, 9).toUpperCase()}`;

                const payment = await paymentService.processPayment({
                    orderId: order.id,
                    userId: user.id,
                    amount: total,
                    paymentMethod,
                    transactionReference,
                });

                if (payment.status === 1 || payment.status === 0) { // 1=COMPLETED, 0=PENDING
                    // Clear cart
                    await clearCart();

                    toast.success('Payment processed successfully!');
                    navigate('/orders');
                } else {
                    toast.warning('Payment is being processed. Check your orders.');
                    navigate('/orders');
                }
            } catch (paymentError) {
                console.error('Payment error:', paymentError);
                toast.warning('Order created but payment failed. Please retry from orders page.');
                navigate('/orders');
            }
        } catch (error) {
            console.error('Checkout error:', error);
            toast.error(error.response?.data?.error || 'Failed to place order');
        } finally {
            setLoading(false);
        }
    };

    if (!cartItems || cartItems.length === 0) {
        return null;
    }

    const subtotal = cartItems.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    const tax = subtotal * 0.1;
    const shipping = subtotal > 50 ? 0 : 5;
    const total = subtotal + tax + shipping;

    return (
        <div className="checkout-page">
            <div className="checkout-container">
                <h1 className="checkout-title">🛍️ Checkout</h1>

                <div className="checkout-grid">
                    {/* Left Column - Address & Payment */}
                    <div className="checkout-forms">
                        {/* Delivery Address */}
                        <div className="checkout-section glass">
                            <h2>📍 Delivery Address</h2>

                            {addresses.length === 0 ? (
                                <p className="no-addresses">No saved addresses. Please add one below.</p>
                            ) : (
                                <div className="addresses-list">
                                    {addresses.map(addr => (
                                        <label key={addr.id} className={`address-option ${selectedAddress === addr.id.toString() ? 'selected' : ''}`}>
                                            <input
                                                type="radio"
                                                name="address"
                                                value={addr.id}
                                                checked={selectedAddress === addr.id.toString()}
                                                onChange={(e) => setSelectedAddress(e.target.value)}
                                            />
                                            <div className="address-content">
                                                <div className="address-header">
                                                    <strong>{addr.streetAddress}</strong>
                                                    {addr.isDefault && <span className="badge badge-primary">Default</span>}
                                                </div>
                                                <p className="address-details">
                                                    {addr.city}, {addr.state} {addr.postalCode}
                                                    <br />
                                                    {addr.country}
                                                </p>
                                            </div>
                                        </label>
                                    ))}
                                </div>
                            )}

                            <button
                                onClick={() => setShowAddressForm(!showAddressForm)}
                                className="btn btn-secondary btn-block"
                            >
                                {showAddressForm ? 'Cancel' : '+ Add New Address'}
                            </button>

                            {showAddressForm && (
                                <form onSubmit={handleAddAddress} className="address-form">
                                    <div className="form-group">
                                        <input
                                            type="text"
                                            className="form-control"
                                            placeholder="Street Address *"
                                            value={newAddress.streetAddress}
                                            onChange={(e) => setNewAddress({ ...newAddress, streetAddress: e.target.value })}
                                            required
                                        />
                                    </div>
                                    <div className="form-row">
                                        <div className="form-group">
                                            <input
                                                type="text"
                                                className="form-control"
                                                placeholder="City *"
                                                value={newAddress.city}
                                                onChange={(e) => setNewAddress({ ...newAddress, city: e.target.value })}
                                                required
                                            />
                                        </div>
                                        <div className="form-group">
                                            <input
                                                type="text"
                                                className="form-control"
                                                placeholder="State *"
                                                value={newAddress.state}
                                                onChange={(e) => setNewAddress({ ...newAddress, state: e.target.value })}
                                                required
                                            />
                                        </div>
                                    </div>
                                    <div className="form-row">
                                        <div className="form-group">
                                            <input
                                                type="text"
                                                className="form-control"
                                                placeholder="Postal Code *"
                                                value={newAddress.postalCode}
                                                onChange={(e) => setNewAddress({ ...newAddress, postalCode: e.target.value })}
                                                required
                                            />
                                        </div>
                                        <div className="form-group">
                                            <input
                                                type="text"
                                                className="form-control"
                                                placeholder="Country *"
                                                value={newAddress.country}
                                                onChange={(e) => setNewAddress({ ...newAddress, country: e.target.value })}
                                                required
                                            />
                                        </div>
                                    </div>
                                    <button type="submit" className="btn btn-primary btn-block">
                                        Save Address
                                    </button>
                                </form>
                            )}
                        </div>

                        {/* Payment Method */}
                        <div className="checkout-section glass">
                            <h2>💳 Payment Method</h2>

                            <div className="payment-methods">
                                {paymentMethodOptions.map(method => (
                                    <label key={method.value} className={`payment-option ${paymentMethod === method.value ? 'selected' : ''}`}>
                                        <input
                                            type="radio"
                                            name="payment"
                                            value={method.value}
                                            checked={paymentMethod === method.value}
                                            onChange={(e) => setPaymentMethod(parseInt(e.target.value))}
                                        />
                                        <span className="payment-icon">{method.icon}</span>
                                        <span className="payment-label">{method.label.replace(method.icon + ' ', '')}</span>
                                    </label>
                                ))}
                            </div>
                        </div>
                    </div>

                    {/* Right Column - Order Summary */}
                    <div className="order-summary-section glass">
                        <h2>📋 Order Summary</h2>

                        <div className="order-items">
                            {cartItems.map(item => (
                                <div key={item.id} className="order-item">
                                    <span className="item-name">
                                        {item.product?.name || 'Product'} × {item.quantity}
                                    </span>
                                    <span className="item-price">
                                        ${(item.price * item.quantity).toFixed(2)}
                                    </span>
                                </div>
                            ))}
                        </div>

                        <div className="order-totals">
                            <div className="total-row">
                                <span>Subtotal:</span>
                                <span>${subtotal.toFixed(2)}</span>
                            </div>
                            <div className="total-row">
                                <span>Tax (10%):</span>
                                <span>${tax.toFixed(2)}</span>
                            </div>
                            <div className="total-row">
                                <span>Shipping:</span>
                                <span>{shipping === 0 ? <span className="free">FREE</span> : `$${shipping.toFixed(2)}`}</span>
                            </div>
                            <div className="total-divider"></div>
                            <div className="total-row total-final">
                                <span>Total:</span>
                                <span className="total-amount">${total.toFixed(2)}</span>
                            </div>
                        </div>

                        <button
                            onClick={handlePlaceOrder}
                            disabled={loading || !selectedAddress}
                            className="btn btn-primary btn-block btn-large"
                        >
                            {loading ? 'Processing...' : `Place Order - $${total.toFixed(2)}`}
                        </button>

                        <button
                            onClick={() => navigate('/cart')}
                            className="btn btn-secondary btn-block"
                        >
                            ← Back to Cart
                        </button>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default CheckoutPage;
