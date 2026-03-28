import React from 'react';
import ProductManagement from '../admin/ProductManagement';

// Sellers can use the same product management component
// Since the backend filters products by seller, this will show only their products
const SellerProducts = () => {
    return (
        <div>
            <ProductManagement />
        </div>
    );
};

export default SellerProducts;
