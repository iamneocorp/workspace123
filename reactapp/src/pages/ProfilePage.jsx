import React, { useState, useContext, useEffect } from 'react';
import { AuthContext } from '../context/AuthContext';
import { userService } from '../api/userService';
import { addressService } from '../api/addressService';
import { toast } from 'react-toastify';
import './ProfilePage.css';

const ProfilePage = () => {
    const { user, changePassword } = useContext(AuthContext);
    const [activeTab, setActiveTab] = useState('profile');
    const [loading, setLoading] = useState(false);
    const [addresses, setAddresses] = useState([]);

    // Profile form
    const [profileForm, setProfileForm] = useState({
        firstName: '',
        lastName: '',
        email: '',
        phone: '',
    });

    // Password form
    const [passwordForm, setPasswordForm] = useState({
        currentPassword: '',
        newPassword: '',
        confirmPassword: '',
    });

    // Address form
    const [showAddressForm, setShowAddressForm] = useState(false);
    const [editingAddress, setEditingAddress] = useState(null);
    const [addressForm, setAddressForm] = useState({
        streetAddress: '',
        city: '',
        state: '',
        postalCode: '',
        country: '',
        isDefault: false,
        // addressType: 'BOTH',
        addressType: 2,
    });

    useEffect(() => {
        if (user) {
            setProfileForm({
                firstName: user.firstName || '',
                lastName: user.lastName || '',
                email: user.email || '',
                phone: user.phone || '',
            });
            fetchAddresses();
        }
    }, [user]);

    const fetchAddresses = async () => {
        try {
            const data = await addressService.getAddressesByUserId(user.id);
            setAddresses(data || []);
        } catch (error) {
            console.error('Failed to fetch addresses:', error);
        }
    };

    const handleProfileUpdate = async (e) => {
        e.preventDefault();
        setLoading(true);

        try {
            await userService.updateUser(user.id, profileForm);
            toast.success('Profile updated successfully!');
            // Update local storage
            const updatedUser = { ...user, ...profileForm };
            localStorage.setItem('user', JSON.stringify(updatedUser));
        } catch (error) {
            toast.error(error.response?.data?.error || 'Failed to update profile');
        } finally {
            setLoading(false);
        }
    };

    const handlePasswordChange = async (e) => {
        e.preventDefault();

        if (passwordForm.newPassword !== passwordForm.confirmPassword) {
            toast.error('New passwords do not match!');
            return;
        }

        if (passwordForm.newPassword.length < 6) {
            toast.error('Password must be at least 6 characters long!');
            return;
        }

        setLoading(true);

        try {
            await changePassword(passwordForm.currentPassword, passwordForm.newPassword);
            toast.success('Password changed successfully!');
            setPasswordForm({
                currentPassword: '',
                newPassword: '',
                confirmPassword: '',
            });
        } catch (error) {
            toast.error(error.response?.data?.error || 'Failed to change password');
        } finally {
            setLoading(false);
        }
    };

    const handleAddressSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);

        try {
            if (editingAddress) {
                await addressService.updateAddress(editingAddress.id, addressForm);
                toast.success('Address updated successfully!');
            } else {
                await addressService.createAddress({
                    ...addressForm,
                    userId: user.id,
                });
                toast.success('Address added successfully!');
            }

            setShowAddressForm(false);
            setEditingAddress(null);
            setAddressForm({
                streetAddress: '',
                city: '',
                state: '',
                postalCode: '',
                country: '',
                isDefault: false,
                addressType: 2,
            });
            fetchAddresses();
        } catch (error) {
            toast.error('Failed to save address');
        } finally {
            setLoading(false);
        }
    };

    const handleEditAddress = (address) => {
        setEditingAddress(address);
        setAddressForm({
            streetAddress: address.streetAddress,
            city: address.city,
            state: address.state,
            postalCode: address.postalCode,
            country: address.country,
            isDefault: address.isDefault,
            addressType: address.addressType,
        });
        setShowAddressForm(true);
    };

    const handleDeleteAddress = async (id) => {
        if (window.confirm('Are you sure you want to delete this address?')) {
            try {
                await addressService.deleteAddress(id);
                toast.success('Address deleted successfully!');
                fetchAddresses();
            } catch (error) {
                toast.error('Failed to delete address');
            }
        }
    };

    if (!user) {
        return <div className="loading-spinner"><div className="spinner"></div></div>;
    }

    return (
        <div className="profile-page">
            <div className="profile-container">
                {/* Header */}
                <div className="profile-header glass">
                    <div className="user-avatar">
                        {user.firstName?.[0]}{user.lastName?.[0]}
                    </div>
                    <div className="user-info">
                        <h1>{user.firstName} {user.lastName}</h1>
                        <p>{user.email}</p>
                        <span className={`role-badge badge badge-${user.role === 0 ? 'danger' : user.role === 1 ? 'warning' : 'primary'}`}>
                            {user.role === 0 ? 'ADMIN' : user.role === 1 ? 'SELLER' : 'CUSTOMER'}
                        </span>
                    </div>
                </div>

                {/* Tabs */}
                <div className="profile-tabs glass">
                    <button
                        className={`tab-btn ${activeTab === 'profile' ? 'active' : ''}`}
                        onClick={() => setActiveTab('profile')}
                    >
                        👤 Profile
                    </button>
                    <button
                        className={`tab-btn ${activeTab === 'password' ? 'active' : ''}`}
                        onClick={() => setActiveTab('password')}
                    >
                        🔒 Password
                    </button>
                    <button
                        className={`tab-btn ${activeTab === 'addresses' ? 'active' : ''}`}
                        onClick={() => setActiveTab('addresses')}
                    >
                        📍 Addresses
                    </button>
                </div>

                {/* Tab Content */}
                <div className="profile-content glass">
                    {/* Profile Tab */}
                    {activeTab === 'profile' && (
                        <form onSubmit={handleProfileUpdate} className="profile-form">
                            <h2>Edit Profile</h2>

                            <div className="form-row">
                                <div className="form-group">
                                    <label className="form-label">First Name</label>
                                    <input
                                        type="text"
                                        className="form-control"
                                        value={profileForm.firstName}
                                        onChange={(e) => setProfileForm({ ...profileForm, firstName: e.target.value })}
                                        required
                                    />
                                </div>

                                <div className="form-group">
                                    <label className="form-label">Last Name</label>
                                    <input
                                        type="text"
                                        className="form-control"
                                        value={profileForm.lastName}
                                        onChange={(e) => setProfileForm({ ...profileForm, lastName: e.target.value })}
                                        required
                                    />
                                </div>
                            </div>

                            <div className="form-group">
                                <label className="form-label">Email</label>
                                <input
                                    type="email"
                                    className="form-control"
                                    value={profileForm.email}
                                    onChange={(e) => setProfileForm({ ...profileForm, email: e.target.value })}
                                    required
                                />
                            </div>

                            <div className="form-group">
                                <label className="form-label">Phone</label>
                                <input
                                    type="tel"
                                    className="form-control"
                                    value={profileForm.phone}
                                    onChange={(e) => setProfileForm({ ...profileForm, phone: e.target.value })}
                                />
                            </div>

                            <button type="submit" className="btn btn-primary btn-large" disabled={loading}>
                                {loading ? 'Updating...' : 'Update Profile'}
                            </button>
                        </form>
                    )}

                    {/* Password Tab */}
                    {activeTab === 'password' && (
                        <form onSubmit={handlePasswordChange} className="profile-form">
                            <h2>Change Password</h2>

                            <div className="form-group">
                                <label className="form-label">Current Password</label>
                                <input
                                    type="password"
                                    className="form-control"
                                    value={passwordForm.currentPassword}
                                    onChange={(e) => setPasswordForm({ ...passwordForm, currentPassword: e.target.value })}
                                    required
                                />
                            </div>

                            <div className="form-group">
                                <label className="form-label">New Password</label>
                                <input
                                    type="password"
                                    className="form-control"
                                    value={passwordForm.newPassword}
                                    onChange={(e) => setPasswordForm({ ...passwordForm, newPassword: e.target.value })}
                                    required
                                    minLength={6}
                                />
                            </div>

                            <div className="form-group">
                                <label className="form-label">Confirm New Password</label>
                                <input
                                    type="password"
                                    className="form-control"
                                    value={passwordForm.confirmPassword}
                                    onChange={(e) => setPasswordForm({ ...passwordForm, confirmPassword: e.target.value })}
                                    required
                                />
                            </div>

                            <button type="submit" className="btn btn-primary btn-large" disabled={loading}>
                                {loading ? 'Changing...' : 'Change Password'}
                            </button>
                        </form>
                    )}

                    {/* Addresses Tab */}
                    {activeTab === 'addresses' && (
                        <div className="addresses-section">
                            <div className="addresses-header">
                                <h2>My Addresses</h2>
                                <button
                                    onClick={() => {
                                        setEditingAddress(null);
                                        setAddressForm({
                                            streetAddress: '',
                                            city: '',
                                            state: '',
                                            postalCode: '',
                                            country: '',
                                            isDefault: false,
                                            addressType: 2,
                                        });
                                        setShowAddressForm(!showAddressForm);
                                    }}
                                    className="btn btn-primary"
                                >
                                    {showAddressForm ? 'Cancel' : '+ Add Address'}
                                </button>
                            </div>

                            {showAddressForm && (
                                <form onSubmit={handleAddressSubmit} className="address-form card">
                                    <h3>{editingAddress ? 'Edit Address' : 'Add New Address'}</h3>

                                    <div className="form-group">
                                        <label className="form-label">Street Address</label>
                                        <input
                                            type="text"
                                            className="form-control"
                                            value={addressForm.streetAddress}
                                            onChange={(e) => setAddressForm({ ...addressForm, streetAddress: e.target.value })}
                                            required
                                        />
                                    </div>

                                    <div className="form-row">
                                        <div className="form-group">
                                            <label className="form-label">City</label>
                                            <input
                                                type="text"
                                                className="form-control"
                                                value={addressForm.city}
                                                onChange={(e) => setAddressForm({ ...addressForm, city: e.target.value })}
                                                required
                                            />
                                        </div>

                                        <div className="form-group">
                                            <label className="form-label">State</label>
                                            <input
                                                type="text"
                                                className="form-control"
                                                value={addressForm.state}
                                                onChange={(e) => setAddressForm({ ...addressForm, state: e.target.value })}
                                                required
                                            />
                                        </div>
                                    </div>

                                    <div className="form-row">
                                        <div className="form-group">
                                            <label className="form-label">Postal Code</label>
                                            <input
                                                type="text"
                                                className="form-control"
                                                value={addressForm.postalCode}
                                                onChange={(e) => setAddressForm({ ...addressForm, postalCode: e.target.value })}
                                                required
                                            />
                                        </div>

                                        <div className="form-group">
                                            <label className="form-label">Country</label>
                                            <input
                                                type="text"
                                                className="form-control"
                                                value={addressForm.country}
                                                onChange={(e) => setAddressForm({ ...addressForm, country: e.target.value })}
                                                required
                                            />
                                        </div>
                                    </div>

                                    <div className="form-group">
                                        <label className="checkbox-label">
                                            <input
                                                type="checkbox"
                                                checked={addressForm.isDefault}
                                                onChange={(e) => setAddressForm({ ...addressForm, isDefault: e.target.checked })}
                                            />
                                            Set as default address
                                        </label>
                                    </div>

                                    <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
                                        {loading ? 'Saving...' : editingAddress ? 'Update Address' : 'Add Address'}
                                    </button>
                                </form>
                            )}

                            <div className="addresses-list">
                                {addresses.length === 0 ? (
                                    <p className="no-addresses">No addresses saved yet.</p>
                                ) : (
                                    addresses.map(address => (
                                        <div key={address.id} className="address-card card">
                                            <div className="address-header">
                                                <strong>{address.streetAddress}</strong>
                                                {address.isDefault && (
                                                    <span className="badge badge-primary">Default</span>
                                                )}
                                            </div>
                                            <p className="address-details">
                                                {address.city}, {address.state} {address.postalCode}
                                                <br />
                                                {address.country}
                                            </p>
                                            <div className="address-actions">
                                                <button
                                                    onClick={() => handleEditAddress(address)}
                                                    className="btn btn-sm btn-secondary"
                                                >
                                                    Edit
                                                </button>
                                                <button
                                                    onClick={() => handleDeleteAddress(address.id)}
                                                    className="btn btn-sm btn-danger"
                                                >
                                                    Delete
                                                </button>
                                            </div>
                                        </div>
                                    ))
                                )}
                            </div>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
};

export default ProfilePage;
