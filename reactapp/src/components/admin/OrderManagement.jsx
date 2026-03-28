import React, { useState, useEffect } from 'react';
import { orderService } from '../../api/orderService';
import { toast } from 'react-toastify';
import '../admin/ProductManagement.css';

const OrderManagement = () => {
    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchOrders();
    }, []);

    const fetchOrders = async () => {
        try {
            setLoading(true);
            const data = await orderService.getAllOrders();
            setOrders(data || []);
        } catch (error) {
            console.error('Failed to fetch orders:', error);
            toast.error('Failed to load orders');
        } finally {
            setLoading(false);
        }
    };

    const handleUpdateStatus = async (id) => {
        const statusOptions = [
            '0 - PENDING',
            '1 - CONFIRMED',
            '2 - PACKED',
            '3 - SHIPPED',
            '4 - DELIVERED',
            '5 - CANCELLED'
        ];

        const choice = prompt(
            'Select new status:\n' + statusOptions.join('\n') +
            '\n\nEnter the number (0-5):'
        );

        if (choice && ['0', '1', '2', '3', '4', '5'].includes(choice)) {
            try {
                await orderService.updateOrderStatus(id, parseInt(choice));
                toast.success('Order status updated successfully!');
                fetchOrders();
            } catch (error) {
                toast.error('Failed to update order status');
            }
        } else if (choice !== null) {
            toast.error('Invalid status. Choose 0-5.');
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
                <h2>🛒 Order Management</h2>
                <p style={{ margin: 0, color: '#666' }}>{orders.length} orders</p>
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
                                    <th>Total</th>
                                    <th>Status</th>
                                    <th>Address</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                {orders.length === 0 ? (
                                    <tr>
                                        <td colSpan="6" style={{ textAlign: 'center', padding: '40px' }}>
                                            No orders found
                                        </td>
                                    </tr>
                                ) : (
                                    orders.map(order => (
                                        <tr key={order.id}>
                                            <td><strong>#{order.id}</strong></td>
                                            <td>{new Date(order.createdAt).toLocaleDateString()}</td>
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

export default OrderManagement;
