import React, { useState, useEffect } from 'react';
import { userService } from '../../api/userService';
import { toast } from 'react-toastify';
import '../admin/ProductManagement.css';

const UserManagement = () => {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchUsers();
    }, []);

    const fetchUsers = async () => {
        try {
            setLoading(true);
            const data = await userService.getAllUsers(0, 1000);
            setUsers(data.content || data || []);
        } catch (error) {
            console.error('Failed to fetch users:', error);
            toast.error('Failed to load users');
        } finally {
            setLoading(false);
        }
    };

    const handleChangeRole = async (userId) => {
        const newRole = prompt('Enter new role (0=ADMIN, 1=SELLER, 2=CUSTOMER):');
        if (newRole !== null && ['0', '1', '2'].includes(newRole)) {
            try {
                await userService.updateUserRole(userId, newRole);
                toast.success('User role updated successfully!');
                fetchUsers();
            } catch (error) {
                toast.error('Failed to update user role');
            }
        } else if (newRole !== null) {
            toast.error('Invalid role. Use 0, 1, or 2.');
        }
    };

    const getRoleName = (role) => {
        const roles = { 0: 'ADMIN', 1: 'SELLER', 2: 'CUSTOMER' };
        return roles[role] || 'UNKNOWN';
    };

    const getRoleBadgeClass = (role) => {
        const classes = { 0: 'badge-danger', 1: 'badge-warning', 2: 'badge-primary' };
        return classes[role] || 'badge-secondary';
    };

    return (
        <div className="product-management">
            <div className="management-header glass">
                <h2>👥 User Management</h2>
                <p style={{ margin: 0, color: '#666' }}>{users.length} users</p>
            </div>

            {loading ? (
                <div className="loading-spinner"><div className="spinner"></div></div>
            ) : (
                <div className="products-table glass">
                    <div className="table-container">
                        <table>
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Name</th>
                                    <th>Email</th>
                                    <th>Username</th>
                                    <th>Role</th>
                                    <th>Status</th>
                                    <th>Created</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                {users.length === 0 ? (
                                    <tr>
                                        <td colSpan="8" style={{ textAlign: 'center', padding: '40px' }}>
                                            No users found
                                        </td>
                                    </tr>
                                ) : (
                                    users.map(user => (
                                        <tr key={user.id}>
                                            <td>{user.id}</td>
                                            <td><strong>{user.firstName} {user.lastName}</strong></td>
                                            <td>{user.email}</td>
                                            <td>{user.username}</td>
                                            <td>
                                                <span className={`badge ${getRoleBadgeClass(user.role)}`}>
                                                    {getRoleName(user.role)}
                                                </span>
                                            </td>
                                            <td>
                                                <span className={`badge ${user.isActive ? 'badge-success' : 'badge-danger'}`}>
                                                    {user.isActive ? 'Active' : 'Inactive'}
                                                </span>
                                            </td>
                                            <td>{new Date(user.createdAt).toLocaleDateString()}</td>
                                            <td>
                                                <div className="action-buttons">
                                                    <button
                                                        onClick={() => handleChangeRole(user.id)}
                                                        className="btn btn-sm btn-primary"
                                                        title="Change Role"
                                                    >
                                                        🔄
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

export default UserManagement;
