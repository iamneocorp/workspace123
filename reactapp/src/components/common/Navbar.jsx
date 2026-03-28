import React, { useContext } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { AuthContext } from '../../context/AuthContext';
import { CartContext } from '../../context/CartContext';
import NotificationBell from './NotificationBell';
import './Navbar.css';

const Navbar = () => {
    const { user, logout, isAdmin, isSeller, isCustomer } = useContext(AuthContext);
    const { getCartItemCount } = useContext(CartContext);
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <nav className="navbar glass">
            <div className="navbar-container">
                <Link to="/" className="navbar-brand">
                    🛍️ <span>MarketPlace</span>
                </Link>

                <div className="navbar-menu">
                    <Link to="/" className="nav-link">Home</Link>
                    <Link to="/shop" className="nav-link">Shop</Link>

                    {user ? (
                        <>
                            {isCustomer() && (
                                <>
                                    <Link to="/wishlist" className="nav-link">❤️ Wishlist</Link>
                                    <Link to="/cart" className="nav-link cart-link">
                                        🛒 Cart
                                        {getCartItemCount() > 0 && (
                                            <span className="cart-badge">{getCartItemCount()}</span>
                                        )}
                                    </Link>
                                    <Link to="/orders" className="nav-link">📦 Orders</Link>
                                </>
                            )}

                            {isAdmin() && (
                                <Link to="/admin" className="nav-link">👑 Admin Panel</Link>
                            )}

                            {isSeller() && (
                                <Link to="/seller" className="nav-link">🏪 Seller Panel</Link>
                            )}

                            <NotificationBell />

                            <div className="nav-user-menu">
                                <button className="nav-user-btn">
                                    👤 {user.firstName}
                                </button>
                                <div className="user-dropdown">
                                    <Link to="/profile" className="dropdown-item">Profile</Link>
                                    {(isAdmin() || isCustomer()) && (
                                        <Link to="/orders" className="dropdown-item">My Orders</Link>
                                    )}
                                    <button onClick={handleLogout} className="dropdown-item logout">
                                        Logout
                                    </button>
                                </div>
                            </div>
                        </>
                    ) : (
                        <>
                            <Link to="/login" className="btn btn-primary">Login</Link>
                            <Link to="/register" className="btn btn-secondary">Register</Link>
                        </>
                    )}
                </div>
            </div>
        </nav>
    );
};

export default Navbar;
