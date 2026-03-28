import React, { useState, useEffect } from 'react';
import { orderService } from '../../api/orderService';
import { productService } from '../../api/productService';
import { notificationService } from '../../api/notificationService';
import { toast } from 'react-toastify';
import '../admin/ProductManagement.css';
import './SellerOrders.css';

const SellerOrders = () => {
    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchOrders();
    }, []);

    const fetchOrders = async () => {
        try {
            setLoading(true);
            const ordersData = await orderService.getSellerOrders();

            // Fetch items and product details for each order
            const ordersWithItems = await Promise.all(
                ordersData.map(async (order) => {
                    try {
                        // Fetch order items
                        const items = await orderService.getOrderItems(order.id);

                        // Fetch product details for each item
                        const itemsWithProducts = await Promise.all(
                            items.map(async (item) => {
                                try {
                                    const product = await productService.getProductById(item.productId);
                                    return {
                                        ...item,
                                        product,
                                        productName: product.name
                                    };
                                } catch (error) {
                                    console.error(`Failed to fetch product ${item.productId}:`, error);
                                    return {
                                        ...item,
                                        productName: 'Unknown Product'
                                    };
                                }
                            })
                        );

                        return {
                            ...order,
                            items: itemsWithProducts
                        };
                    } catch (error) {
                        console.error(`Failed to fetch items for order ${order.id}:`, error);
                        return {
                            ...order,
                            items: []
                        };
                    }
                })
            );

            setOrders(ordersWithItems || []);
        } catch (error) {
            console.error('Failed to fetch orders:', error);
            toast.error('Failed to load orders');
        } finally {
            setLoading(false);
        }
    };

    const handleUpdateStatus = async (id) => {
        const statusOptions = [
            '1 - CONFIRMED',
            '2 - PACKED',
            '3 - SHIPPED'
        ];

        const choice = prompt(
            'Select new status:\n' + statusOptions.join('\n') +
            '\n\nEnter the number (1, 2, or 3):'
        );

        if (choice && ['1', '2', '3'].includes(choice)) {
            try {
                const newStatus = parseInt(choice);
                await orderService.updateOrderStatus(id, newStatus);
                toast.success('Order status updated successfully!');

                // Find the order to get customer ID
                const order = orders.find(o => o.id === id);

                // Notify customer about status update
                if (order && order.userId) {
                    try {
                        const statusNames = {
                            1: 'CONFIRMED',
                            2: 'PACKED',
                            3: 'SHIPPED'
                        };

                        await notificationService.createNotification({
                            userId: order.userId,
                            type: 'ORDER',
                            title: 'Order Status Updated',
                            message: `Your order #${id} is now ${statusNames[newStatus]}`,
                            isRead: false
                        });
                    } catch (notifError) {
                        console.error('Failed to create status update notification:', notifError);
                    }
                }

                fetchOrders();
            } catch (error) {
                toast.error('Failed to update order status');
            }
        } else if (choice !== null) {
            toast.error('Invalid selection. Sellers can only set: CONFIRMED (1), PACKED (2), SHIPPED (3)');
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

    return (
        <div className="product-management">
            <div className="management-header glass">
                <h2>🛒 My Orders</h2>
                <p style={{ margin: 0, color: '#666' }}>{orders.length} orders for my products</p>
            </div>

            {loading ? (
                <div className="loading-spinner"><div className="spinner"></div></div>
            ) : (
                <div className="products-table glass">
                    <div className="table-container">
                        <table>
                            <thead>
                                <tr>
                                    <th>Order ID</th>
                                    <th>Date</th>
                                    <th>Products</th>
                                    <th>Total</th>
                                    <th>Status</th>
                                    <th>Address</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                {orders.length === 0 ? (
                                    <tr>
                                        <td colSpan="7" style={{ textAlign: 'center', padding: '40px' }}>
                                            No orders for your products yet
                                        </td>
                                    </tr>
                                ) : (
                                    orders.map(order => (
                                        <tr key={order.id}>
                                            <td><strong>#{order.id}</strong></td>
                                            <td>{new Date(order.createdAt).toLocaleDateString()}</td>
                                            <td>
                                                <div className="order-products">
                                                    {order.items && order.items.length > 0 ? (
                                                        order.items.map((item, index) => (
                                                            <div key={index} className="product-item">
                                                                <div className="product-image-small">
                                                                    {item.product?.imageUrl ? (
                                                                        <img
                                                                            src={item.product.imageUrl}
                                                                            alt={item.productName}
                                                                            onError={(e) => e.target.src = 'https://via.placeholder.com/40?text=📦'}
                                                                        />
                                                                    ) : (
                                                                        <span>📦</span>
                                                                    )}
                                                                </div>
                                                                <div className="product-info-small">
                                                                    <div className="product-name-small">{item.productName}</div>
                                                                    <div className="product-meta-small">Qty: {item.quantity}</div>
                                                                </div>
                                                            </div>
                                                        ))
                                                    ) : (
                                                        <span>No items</span>
                                                    )}
                                                </div>
                                            </td>
                                            <td><strong>${order.totalAmount.toFixed(2)}</strong></td>
                                            <td>
                                                <span className={`badge ${getStatusBadgeClass(order.status)}`}>
                                                    {getStatusName(order.status)}
                                                </span>
                                            </td>
                                            <td style={{ maxWidth: '200px', overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                                                {order.shippingAddress}
                                            </td>
                                            <td>
                                                <div className="action-buttons">
                                                    <button
                                                        onClick={() => handleUpdateStatus(order.id)}
                                                        className="btn btn-sm btn-primary"
                                                        title="Update Status"
                                                        disabled={order.status === 4 || order.status === 5}
                                                    >
                                                        📝
                                                    </button>
                                                </div>
                                            </td>
                                        </tr>
                                    ))
                                )}
                            </tbody>
                        </table>
                    </div>
                </div>
            )}
        </div>
    );
};

export default SellerOrders;
