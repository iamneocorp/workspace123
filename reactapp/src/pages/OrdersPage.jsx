import React, { useState, useEffect, useContext } from 'react';
import { orderService } from '../api/orderService';
import { paymentService } from '../api/paymentService';
import { notificationService } from '../api/notificationService';
import { getPaymentMethodLabel, getPaymentStatusName, getPaymentStatusBadgeClass } from '../utils/paymentEnums';
import { AuthContext } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';
import './OrdersPage.css';

const OrdersPage = () => {
    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);
    const [selectedOrder, setSelectedOrder] = useState(null);
    const { user, isAdmin, isCustomer } = useContext(AuthContext);
    const navigate = useNavigate();

    useEffect(() => {
        fetchOrders();
    }, [user]);

    const fetchOrders = async () => {
        if (!user) return;

        try {
            setLoading(true);
            let data;

            if (isAdmin()) {
                data = await orderService.getAllOrders();
            } else if (isCustomer()) {
                data = await orderService.getOrdersByUserId(user.id);
            }
            console.log(data);
            // if(){

            // }


            setOrders(data || []);
        } catch (error) {
            console.error('Failed to fetch orders:', error);
            setOrders([]);
        } finally {
            setLoading(false);
        }
    };

    const fetchOrderDetails = async (orderId) => {
        try {
            const data = await orderService.getOrderById(orderId);

            // Fetch payment information for this order
            try {
                const payments = await paymentService.getPaymentsByOrderId(orderId);
                data.payment = payments && payments.length > 0 ? payments[0] : null;
            } catch (paymentError) {
                console.error('Failed to fetch payment:', paymentError);
                data.payment = null;
            }

            setSelectedOrder(data);
            console.log(selectedOrder);

        } catch (error) {
            console.error('Failed to fetch order details:', error);
        }
    };

    // Map numeric status to string name
    const getStatusName = (status) => {
        const statusNames = {
            0: 'PENDING',
            1: 'CONFIRMED',
            2: 'PACKED',
            3: 'SHIPPED',
            4: 'DELIVERED',
            5: 'CANCELLED'
        };
        return statusNames[status] || `UNKNOWN (${status})`;
    };

    // Map numeric status to badge class
    const getStatusBadgeClass = (status) => {
        const statusClasses = {
            0: 'badge-warning',   // PENDING
            1: 'badge-info',      // CONFIRMED
            2: 'badge-info',      // PACKED
            3: 'badge-primary',   // SHIPPED
            4: 'badge-success',   // DELIVERED
            5: 'badge-danger'     // CANCELLED
        };
        return statusClasses[status] || 'badge-secondary';
    };

    // Map numeric status to icon
    const getStatusIcon = (status) => {
        const icons = {
            0: '⏳',  // PENDING
            1: '✓',   // CONFIRMED
            2: '📦',  // PACKED
            3: '🚚',  // SHIPPED
            4: '✅',  // DELIVERED
            5: '❌'   // CANCELLED
        };
        return icons[status] || '📋';
    };

    const formatDate = (dateString) => {
        return new Date(dateString).toLocaleDateString('en-US', {
            year: 'numeric',
            month: 'long',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
        });
    };

    const handleCancelOrder = async (orderId, currentStatus) => {
        // Only allow cancellation for PENDING (0), CONFIRMED (1), or PACKED (2)
        if (currentStatus >= 3) {
            toast.error('Cannot cancel order that has been shipped or delivered');
            return;
        }

        if (currentStatus === 5) {
            toast.info('Order is already cancelled');
            return;
        }

        // Confirm cancellation
        const confirmed = window.confirm(
            'Are you sure you want to cancel this order?\n\n' +
            'This action cannot be undone.'
        );

        if (!confirmed) return;

        try {
            // Update order status to CANCELLED (5)
            await orderService.updateOrderStatus(orderId, 5);
            toast.success('Order cancelled successfully');
            console.log(selectedOrder);
            // Notify seller(s) about cancellation
            if (selectedOrder && selectedOrder.items) {
                try {
                    const sellerIds = [...new Set(selectedOrder.items.map(item => item.product?.sellerId).filter(Boolean))];

                    for (const sellerId of sellerIds) {
                        await notificationService.createNotification({
                            userId: sellerId,
                            type: 'ORDER',
                            title: 'Order Cancelled',
                            message: `Customer cancelled order #${orderId}`,
                            isRead: false
                        });
                    }
                } catch (notifError) {
                    console.error('Failed to create cancellation notification:', notifError);
                }
            }

            // Refresh orders list
            await fetchOrders();

            // Update selected order if it's the one being cancelled
            if (selectedOrder && selectedOrder.order.id === orderId) {
                await fetchOrderDetails(orderId);
            }
        } catch (error) {
            console.error('Failed to cancel order:', error);
            toast.error(error.response?.data?.message || 'Failed to cancel order');
        }
    };

    const canCancelOrder = (status) => {
        // Can cancel if status is PENDING (0), CONFIRMED (1), or PACKED (2)
        return status >= 0 && status <= 2;
    };

    if (loading) {
        return (
            <div className="loading-spinner">
                <div className="spinner"></div>
            </div>
        );
    }

    return (
        <div className="orders-page">
            <div className="orders-container">
                <div className="orders-header glass">
                    <h1>📦 {isAdmin() ? 'All Orders' : 'My Orders'}</h1>
                    <p>{orders.length} order(s) found</p>
                </div>

                {orders.length === 0 ? (
                    <div className="no-orders glass">
                        <div className="empty-icon">📦</div>
                        <h2>No Orders Yet</h2>
                        <p>You haven't placed any orders yet.</p>
                        {isCustomer() && (
                            <button onClick={() => navigate('/shop')} className="btn btn-primary btn-large">
                                Start Shopping
                            </button>
                        )}
                    </div>
                ) : (
                    <div className="orders-grid">
                        {/* Orders List */}
                        <div className="orders-list glass">
                            {orders.map((order) => (
                                <div
                                    key={order.id}
                                    className={`order-card ${selectedOrder?.order?.id === order.id ? 'selected' : ''}`}
                                    onClick={() => fetchOrderDetails(order.id)}
                                >
                                    <div className="order-header">
                                        <div className="order-id">
                                            <strong>Order #{order.id}</strong>
                                            <span className={`badge ${getStatusBadgeClass(order.status)}`}>
                                                {getStatusIcon(order.status)} {getStatusName(order.status)}
                                            </span>
                                        </div>
                                        <div className="order-date">
                                            {formatDate(order.createdAt)}
                                        </div>
                                    </div>

                                    <div className="order-info">
                                        <div className="order-total">
                                            Total: <strong>${order.totalAmount.toFixed(2)}</strong>
                                        </div>
                                        {order.shippingAddress && (
                                            <div className="order-address">
                                                📍 {order.shippingAddress.substring(0, 50)}
                                                {order.shippingAddress.length > 50 ? '...' : ''}
                                            </div>
                                        )}
                                    </div>

                                    <div className="order-actions">
                                        <button className="btn btn-sm btn-secondary">
                                            View Details →
                                        </button>
                                    </div>
                                </div>
                            ))}
                        </div>

                        {/* Order Details Sidebar */}
                        {selectedOrder && (
                            <div className="order-details glass">
                                <h2>Order Details</h2>

                                <div className="detail-section">
                                    <h3>Order Information</h3>
                                    <div className="detail-row">
                                        <span>Order ID:</span>
                                        <strong>#{selectedOrder.order.id}</strong>
                                    </div>
                                    <div className="detail-row">
                                        <span>Status:</span>
                                        <span className={`badge ${getStatusBadgeClass(selectedOrder.order.status)}`}>
                                            {getStatusIcon(selectedOrder.order.status)} {getStatusName(selectedOrder.order.status)}
                                        </span>
                                    </div>
                                    <div className="detail-row">
                                        <span>Order Date:</span>
                                        <span>{formatDate(selectedOrder.order.createdAt)}</span>
                                    </div>
                                    <div className="detail-row">
                                        <span>Total Amount:</span>
                                        <strong className="amount">${selectedOrder.order.totalAmount.toFixed(2)}</strong>
                                    </div>
                                </div>

                                {selectedOrder.order.shippingAddress && (
                                    <div className="detail-section">
                                        <h3>Shipping Address</h3>
                                        <p className="address-text">{selectedOrder.order.shippingAddress}</p>
                                    </div>
                                )}

                                {selectedOrder.payment && (
                                    <div className="detail-section">
                                        <h3>💳 Payment Information</h3>
                                        <div className="detail-row">
                                            <span>Payment Method:</span>
                                            <strong>{getPaymentMethodLabel(selectedOrder.payment.paymentMethod)}</strong>
                                        </div>
                                        <div className="detail-row">
                                            <span>Payment Status:</span>
                                            <span className={`badge ${getPaymentStatusBadgeClass(selectedOrder.payment.status)}`}>
                                                {getPaymentStatusName(selectedOrder.payment.status)}
                                            </span>
                                        </div>
                                        <div className="detail-row">
                                            <span>Payment Amount:</span>
                                            <strong className="amount">${selectedOrder.payment.amount.toFixed(2)}</strong>
                                        </div>
                                        {selectedOrder.payment.transactionReference && (
                                            <div className="detail-row">
                                                <span>Transaction Ref:</span>
                                                <code className="transaction-ref">{selectedOrder.payment.transactionReference}</code>
                                            </div>
                                        )}
                                    </div>
                                )}

                                {selectedOrder.items && selectedOrder.items.length > 0 && (
                                    <div className="detail-section">
                                        <h3>📦 Order Items</h3>
                                        <div className="order-items-list">
                                            {selectedOrder.items.map((item) => (
                                                <div key={item.id} className="order-item">
                                                    <div className="item-image">
                                                        {item.product?.imageUrl ? (
                                                            <img
                                                                src={item.product.imageUrl}
                                                                alt={item.productName}
                                                                onError={(e) => e.target.src = 'https://via.placeholder.com/80?text=No+Image'}
                                                            />
                                                        ) : (
                                                            <div className="item-placeholder">📦</div>
                                                        )}
                                                    </div>
                                                    <div className="item-details">
                                                        <div className="item-name">{item.productName}</div>
                                                        <div className="item-meta">
                                                            <span className="item-quantity">Qty: {item.quantity}</span>
                                                            <span className="item-price">Price: ${item.price.toFixed(2)}</span>
                                                        </div>
                                                    </div>
                                                    <div className="item-subtotal">
                                                        <div className="subtotal-label">Subtotal</div>
                                                        <div className="subtotal-amount">${item.subtotal.toFixed(2)}</div>
                                                    </div>
                                                </div>
                                            ))}
                                        </div>
                                    </div>
                                )}

                                <div className="order-timeline">
                                    <h3>Order Timeline</h3>

                                    {/* Show cancelled notice if order is cancelled */}
                                    {selectedOrder.order.status === 5 && (
                                        <div className="cancelled-notice">
                                            <div className="cancelled-header">
                                                ❌ Order Cancelled
                                            </div>
                                            <p className="cancelled-message">
                                                This order has been cancelled. The order tracking timeline is no longer active.
                                            </p>
                                            {selectedOrder.payment && selectedOrder.payment.status === 1 && (
                                                <div className="refund-notice">
                                                    <div className="refund-icon">💰</div>
                                                    <div className="refund-content">
                                                        <strong>Refund Processing</strong>
                                                        <p>
                                                            Your payment of <strong>${selectedOrder.payment.amount.toFixed(2)}</strong> will be refunded
                                                            to your {getPaymentMethodLabel(selectedOrder.payment.paymentMethod)} within <strong>48 hours</strong>.
                                                        </p>
                                                        <p className="refund-ref">
                                                            Refund Reference: {selectedOrder.payment.transactionReference}
                                                        </p>
                                                    </div>
                                                </div>
                                            )}
                                        </div>
                                    )}

                                    <div className={`timeline ${selectedOrder.order.status === 5 ? 'cancelled-timeline' : ''}`}>
                                        {[0, 1, 2, 3, 4].map((statusNum, index) => (
                                            <div
                                                key={statusNum}
                                                className={`timeline-item ${selectedOrder.order.status >= statusNum && selectedOrder.order.status !== 5 ? 'completed' : ''
                                                    } ${selectedOrder.order.status === statusNum && selectedOrder.order.status !== 5 ? 'current' : ''} ${selectedOrder.order.status === 5 ? 'cancelled-item' : ''}`}
                                            >
                                                <div className="timeline-icon">
                                                    {getStatusIcon(statusNum)}
                                                </div>
                                                <div className="timeline-content">
                                                    <strong>{getStatusName(statusNum)}</strong>
                                                </div>
                                            </div>
                                        ))}
                                    </div>
                                </div>

                                {/* Cancel Order Button - Only for customers and cancelable orders */}
                                {isCustomer() && canCancelOrder(selectedOrder.order.status) && (
                                    <div className="order-actions-section">
                                        <button
                                            onClick={() => handleCancelOrder(selectedOrder.order.id, selectedOrder.order.status)}
                                            className="btn btn-danger btn-block"
                                        >
                                            ❌ Cancel Order
                                        </button>
                                        <p className="cancel-note">
                                            You can cancel this order as it hasn't been shipped yet.
                                        </p>
                                    </div>
                                )}
                            </div>
                        )}
                    </div>
                )}
            </div>
        </div>
    );
};

export default OrdersPage;
