import React, { useState, useEffect, useContext } from 'react';
import { notificationService } from '../api/notificationService';
import { AuthContext } from '../context/AuthContext';
import { toast } from 'react-toastify';
import './NotificationPage.css';

const NotificationsPage = () => {
    const { user } = useContext(AuthContext);
    const [notifications, setNotifications] = useState([]);
    const [loading, setLoading] = useState(true);
    const [filter, setFilter] = useState('all'); // all, unread, read

    useEffect(() => {
        if (user) {
            fetchNotifications();
        }
    }, [user, filter]);

    const fetchNotifications = async () => {
        if (!user) return;

        try {
            setLoading(true);
            const data = await notificationService.getUserNotifications(user.id);

            // Apply filter
            let filtered = data;
            if (filter === 'unread') {
                filtered = data.filter(n => !n.isRead);
            } else if (filter === 'read') {
                filtered = data.filter(n => n.isRead);
            }

            setNotifications(filtered);
        } catch (error) {
            console.error('Failed to fetch notifications:', error);
            toast.error('Failed to load notifications');
        } finally {
            setLoading(false);
        }
    };

    const handleMarkAsRead = async (id) => {
        try {
            await notificationService.markAsRead(id);
            fetchNotifications();
            toast.success('Marked as read');
        } catch (error) {
            console.error('Failed to mark as read:', error);
            toast.error('Failed to mark as read');
        }
    };

    const handleMarkAllAsRead = async () => {
        try {
            await notificationService.markAllAsRead(user.id);
            fetchNotifications();
            toast.success('All notifications marked as read');
        } catch (error) {
            console.error('Failed to mark all as read:', error);
            toast.error('Failed to mark all as read');
        }
    };

    const handleDelete = async (id) => {
        if (!window.confirm('Are you sure you want to delete this notification?')) {
            return;
        }

        try {
            await notificationService.deleteNotification(id);
            fetchNotifications();
            toast.success('Notification deleted');
        } catch (error) {
            console.error('Failed to delete notification:', error);
            toast.error('Failed to delete notification');
        }
    };

    const getNotificationIcon = (type) => {
        const icons = {
            ORDER: '🛒',
            PRODUCT: '📦',
            PAYMENT: '💳',
            SYSTEM: '🔔',
            PROMOTION: '🎁',
            REVIEW: '⭐',
            STOCK: '📊',
        };
        return icons[type] || '🔔';
    };

    const getTypeColor = (type) => {
        const colors = {
            ORDER: '#667eea',
            PRODUCT: '#4caf50',
            PAYMENT: '#ff9800',
            SYSTEM: '#9e9e9e',
            PROMOTION: '#e91e63',
            REVIEW: '#ffc107',
            STOCK: '#f44336',
        };
        return colors[type] || '#667eea';
    };

    const formatDate = (dateString) => {
        return new Date(dateString).toLocaleString('en-US', {
            year: 'numeric',
            month: 'short',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
        });
    };

    const unreadCount = notifications.filter(n => !n.isRead).length;

    return (
        <div className="notifications-page">
            <div className="notifications-container">
                <div className="notifications-header glass">
                    <div className="header-content">
                        <h1>🔔 Notifications</h1>
                        <p>Stay updated with your latest activities</p>
                    </div>

                    {unreadCount > 0 && (
                        <button
                            onClick={handleMarkAllAsRead}
                            className="btn btn-primary"
                        >
                            Mark All as Read ({unreadCount})
                        </button>
                    )}
                </div>

                <div className="notifications-filters glass">
                    <button
                        onClick={() => setFilter('all')}
                        className={`filter-btn ${filter === 'all' ? 'active' : ''}`}
                    >
                        All ({notifications.length})
                    </button>
                    <button
                        onClick={() => setFilter('unread')}
                        className={`filter-btn ${filter === 'unread' ? 'active' : ''}`}
                    >
                        Unread ({notifications.filter(n => !n.isRead).length})
                    </button>
                    <button
                        onClick={() => setFilter('read')}
                        className={`filter-btn ${filter === 'read' ? 'active' : ''}`}
                    >
                        Read ({notifications.filter(n => n.isRead).length})
                    </button>
                </div>

                {loading ? (
                    <div className="loading-spinner">
                        <div className="spinner"></div>
                    </div>
                ) : (
                    <div className="notifications-list">
                        {notifications.length === 0 ? (
                            <div className="no-notifications glass">
                                <div className="empty-icon">🔔</div>
                                <h3>No Notifications</h3>
                                <p>
                                    {filter === 'unread'
                                        ? "You're all caught up! No unread notifications."
                                        : filter === 'read'
                                            ? "No read notifications yet."
                                            : "You don't have any notifications yet."}
                                </p>
                            </div>
                        ) : (
                            notifications.map(notif => (
                                <div
                                    key={notif.id}
                                    className={`notification-card glass ${!notif.isRead ? 'unread' : ''}`}
                                >
                                    <div
                                        className="notification-type-indicator"
                                        style={{ backgroundColor: getTypeColor(notif.type) }}
                                    />

                                    <div className="notification-icon">
                                        {getNotificationIcon(notif.type)}
                                    </div>

                                    <div className="notification-content">
                                        <div className="notification-type">
                                            {notif.type}
                                        </div>
                                        <p className="notification-message">{notif.message}</p>
                                        <span className="notification-date">
                                            {formatDate(notif.createdAt)}
                                        </span>
                                    </div>

                                    <div className="notification-actions">
                                        {!notif.isRead && (
                                            <button
                                                onClick={() => handleMarkAsRead(notif.id)}
                                                className="btn-icon"
                                                title="Mark as read"
                                            >
                                                ✓
                                            </button>
                                        )}
                                        <button
                                            onClick={() => handleDelete(notif.id)}
                                            className="btn-icon btn-delete"
                                            title="Delete"
                                        >
                                            🗑️
                                        </button>
                                    </div>

                                    {!notif.isRead && <div className="unread-indicator" />}
                                </div>
                            ))
                        )}
                    </div>
                )}
            </div>
        </div>
    );
};

export default NotificationsPage;
