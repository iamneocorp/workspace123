import React, { useState, useEffect } from 'react';
import { Routes, Route, Link, useLocation } from 'react-router-dom';
import { productService } from '../api/productService';
import { categoryService } from '../api/categoryService';
import { userService } from '../api/userService';
import { orderService } from '../api/orderService';
import ProductManagement from '../components/admin/ProductManagement';
import CategoryManagement from '../components/admin/CategoryManagement';
import UserManagement from '../components/admin/UserManagement';
import OrderManagement from '../components/admin/OrderManagement';
import './AdminPanel.css';

const AdminDashboard = () => {
    const [stats, setStats] = useState({
        totalProducts: 0,
        totalOrders: 0,
        totalUsers: 0,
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
            const [products, orders, users] = await Promise.all([
                productService.getProducts(1, 1000).catch(() => ({ data: [] })),
                orderService.getAllOrders().catch(() => []),
                userService.getAllUsers(0, 1000).catch(() => ({ content: [] })),
            ]);

            const totalRevenue = orders.reduce((sum, order) => sum + order.totalAmount, 0);
            const recentOrders = orders.slice(0, 5);
            console.log(users);
            
            setStats({
                totalProducts: products.data?.length || 0,
                totalOrders: orders.length || 0,
                totalUsers: users.length || 0,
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
            <h2>📊 Dashboard Overview</h2>

            <div className="stats-grid">
                <div className="stat-card glass">
                    <div className="stat-icon">📦</div>
                    <div className="stat-info">
                        <h3>{stats.totalProducts}</h3>
                        <p>Total Products</p>
                    </div>
                </div>

                <div className="stat-card glass">
                    <div className="stat-icon">🛒</div>
                    <div className="stat-info">
                        <h3>{stats.totalOrders}</h3>
                        <p>Total Orders</p>
                    </div>
                </div>

                <div className="stat-card glass">
                    <div className="stat-icon">👥</div>
                    <div className="stat-info">
                        <h3>{stats.totalUsers}</h3>
                        <p>Total Users</p>
                    </div>
                </div>

                <div className="stat-card glass">
                    <div className="stat-icon">💰</div>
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

const AdminPanel = () => {
    const location = useLocation();

    const isActive = (path) => {
        return location.pathname.includes(path);
    };

    return (
        <div className="admin-panel">
            <div className="admin-container">
                <div className="admin-sidebar glass">
                    <h2>👑 Admin Panel</h2>

                    <nav className="admin-nav">
                        <Link
                            to="/admin"
                            className={`nav-item ${location.pathname === '/admin' ? 'active' : ''}`}
                        >
                            📊 Dashboard
                        </Link>
                        <Link
                            to="/admin/products"
                            className={`nav-item ${isActive('/admin/products') ? 'active' : ''}`}
                        >
                            📦 Products
                        </Link>
                        <Link
                            to="/admin/categories"
                            className={`nav-item ${isActive('/admin/categories') ? 'active' : ''}`}
                        >
                            🏷️ Categories
                        </Link>
                        <Link
                            to="/admin/users"
                            className={`nav-item ${isActive('/admin/users') ? 'active' : ''}`}
                        >
                            👥 Users
                        </Link>
                        <Link
                            to="/admin/orders"
                            className={`nav-item ${isActive('/admin/orders') ? 'active' : ''}`}
                        >
                            🛒 Orders
                        </Link>
                    </nav>
                </div>

                <div className="admin-content">
                    <Routes>
                        <Route index element={<AdminDashboard />} />
                        <Route path="products" element={<ProductManagement />} />
                        <Route path="categories" element={<CategoryManagement />} />
                        <Route path="users" element={<UserManagement />} />
                        <Route path="orders" element={<OrderManagement />} />
                    </Routes>
                </div>
            </div>
        </div>
    );
};

export default AdminPanel;
