import React, { useState, useEffect, useContext } from 'react';
import { Routes, Route, Link, useLocation } from 'react-router-dom';
import { productService } from '../api/productService';
import { orderService } from '../api/orderService';
import { AuthContext } from '../context/AuthContext';
import SellerProducts from '../components/seller/SellerProducts';
import SellerOrders from '../components/seller/SellerOrders';
import './SellerPanel.css';

const SellerDashboard = () => {
    const { user } = useContext(AuthContext);
    const [stats, setStats] = useState({
        totalProducts: 0,
        totalOrders: 0,
        totalRevenue: 0,
        recentOrders: [],
    });
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchDashboardStats();
    }, []);

    const fetchDashboardStats = async () => {
        try {
            setLoading(true);
            const [products, orders] = await Promise.all([
                productService.getProducts(1, 1000).catch(() => ({ data: [] })),
                orderService.getSellerOrders().catch(() => []),
            ]);
            // console.log(orders);

            // const totalRevenue = orders.reduce((sum, order) => sum + order.totalAmount, 0);
            const totalRevenue = orders.reduce((sum, order) => {
                if (order.status === 5) return sum; // exclude status 5
                return sum + order.totalAmount;
              }, 0);

            // console.log(totalRevenue);
              
            const recentOrders = orders.slice(0, 5);

            setStats({
                totalProducts: products.data?.length || 0,
                totalOrders: orders.length || 0,
                totalRevenue,
                recentOrders,
            });
        } catch (error) {
            console.error('Failed to fetch stats:', error);
        } finally {
            setLoading(false);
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

    if (loading) {
        return <div className="loading-spinner"><div className="spinner"></div></div>;
    }

    return (
        <div className="dashboard-content">
            <h2>📊 Seller Dashboard</h2>

            <div className="stats-grid">
                <div className="stat-card glass">
                    <div className="stat-icon seller-icon">📦</div>
                    <div className="stat-info">
                        <h3>{stats.totalProducts}</h3>
                        <p>My Products</p>
                    </div>
                </div>

                <div className="stat-card glass">
                    <div className="stat-icon seller-icon">🛒</div>
                    <div className="stat-info">
                        <h3>{stats.totalOrders}</h3>
                        <p>My Orders</p>
                    </div>
                </div>

                <div className="stat-card glass">
                    <div className="stat-icon seller-icon">💰</div>
                    <div className="stat-info">
                        <h3>${stats.totalRevenue.toFixed(2)}</h3>
                        <p>Total Revenue</p>
                    </div>
                </div>
            </div>

            <div className="recent-orders glass">
                <h3>Recent Orders</h3>
                {stats.recentOrders.length === 0 ? (
                    <p className="no-data">No orders yet</p>
                ) : (
                    <div className="orders-table">
                        <table>
                            <thead>
                                <tr>
                                    <th>Order ID</th>
                                    <th>Date</th>
                                    <th>Amount</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                {stats.recentOrders.map(order => (
                                    <tr key={order.id}>
                                        <td>#{order.id}</td>
                                        <td>{new Date(order.createdAt).toLocaleDateString()}</td>
                                        <td>${order.totalAmount.toFixed(2)}</td>
                                        <td>
                                            <span className={`badge ${getStatusBadgeClass(order.status)}`}>
                                                {getStatusName(order.status)}
                                            </span>
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                )}
            </div>
        </div>
    );
};

const SellerPanel = () => {
    const location = useLocation();

    const isActive = (path) => {
        return location.pathname.includes(path);
    };

    return (
        <div className="seller-panel">
            <div className="seller-container">
                <div className="seller-sidebar glass">
                    <h2>🏪 Seller Panel</h2>

                    <nav className="seller-nav">
                        <Link
                            to="/seller"
                            className={`nav-item ${location.pathname === '/seller' ? 'active' : ''}`}
                        >
                            📊 Dashboard
                        </Link>
                        <Link
                            to="/seller/products"
                            className={`nav-item ${isActive('/seller/products') ? 'active' : ''}`}
                        >
                            📦 My Products
                        </Link>
                        <Link
                            to="/seller/orders"
                            className={`nav-item ${isActive('/seller/orders') ? 'active' : ''}`}
                        >
                            🛒 My Orders
                        </Link>
                    </nav>
                </div>

                <div className="seller-content">
                    <Routes>
                        <Route index element={<SellerDashboard />} />
                        <Route path="products" element={<SellerProducts />} />
                        <Route path="orders" element={<SellerOrders />} />
                    </Routes>
                </div>
            </div>
        </div>
    );
};

export default SellerPanel;
