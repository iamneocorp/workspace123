import React, { useContext } from 'react';
import { Navigate } from 'react-router-dom';
import { AuthContext } from '../../context/AuthContext';

const ProtectedRoute = ({ children, allowedRoles }) => {
    const { user, loading } = useContext(AuthContext);

    if (loading) {
        return (
            <div className="loading-spinner">
                <div className="spinner"></div>
            </div>
        );
    }

    if (!user) {
        return <Navigate to="/login" replace />;
    }
    console.log(allowedRoles);
    

    if (allowedRoles && !allowedRoles.includes(user.role)) {
        return (
            <div className="unauthorized card" style={{ maxWidth: '600px', margin: '100px auto', textAlign: 'center' }}>
                <h2 style={{ color: '#f44336' }}>⛔ Access Denied</h2>
                <p style={{ margin: '20px 0', color: '#666' }}>
                    You don't have permission to access this page.
                </p>
                <p style={{ color: '#999' }}>Required roles: {allowedRoles.join(', ')}</p>
                <p style={{ color: '#999' }}>Your role: {user.role}</p>
                <button
                    className="btn btn-primary mt-2"
                    onClick={() => window.history.back()}
                >
                    Go Back
                </button>
            </div>
        );
    }

    return children;
};

export default ProtectedRoute;
