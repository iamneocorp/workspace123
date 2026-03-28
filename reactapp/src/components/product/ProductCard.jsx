import React, { useContext } from 'react';
import { useNavigate } from 'react-router-dom';
import { CartContext } from '../../context/CartContext';
import { AuthContext } from '../../context/AuthContext';
import { toast } from 'react-toastify';
import './ProductCard.css';

const ProductCard = ({ product }) => {
    const navigate = useNavigate();
    const { addToCart } = useContext(CartContext);
    const { user, isCustomer } = useContext(AuthContext);

    const handleAddToCart = async (e) => {
        e.stopPropagation();

        if (!user) {
            toast.info('Please login to add items to cart');
            navigate('/login');
            return;
        }

        if (!isCustomer()) {
            toast.error('Only customers can add items to cart');
            return;
        }

        try {
            const price = product.discountPrice || product.price;
            await addToCart(product.id, 1, price);
        } catch (error) {
            // Error already handled in CartContext
        }
    };

    const handleProductClick = () => {
        navigate(`/product/${product.id}`);
    };

    const formatPrice = (price) => {
        return `$${Number(price).toFixed(2)}`;
    };

    return (
        <div className="product-card card" onClick={handleProductClick}>
            <div className="product-image-container">
                {product.imageUrl ? (
                    <img src={product.imageUrl} alt={product.name} className="product-image" />
                ) : (
                    <div className="product-placeholder">
                        <span>📦</span>
                    </div>
                )}
                {product.discountPrice && product.discountPrice < product.price && (
                    <span className="discount-badge">
                        SALE
                    </span>
                )}
                {product.stockQuantity === 0 && (
                    <span className="stock-badge out-of-stock">
                        Out of Stock
                    </span>
                )}
                {product.stockQuantity > 0 && product.stockQuantity < 10 && (
                    <span className="stock-badge low-stock">
                        Only {product.stockQuantity} left
                    </span>
                )}
            </div>

            <div className="product-info">
                <h3 className="product-name">{product.name}</h3>

                {product.description && (
                    <p className="product-description">
                        {product.description.length > 80
                            ? `${product.description.substring(0, 80)}...`
                            : product.description}
                    </p>
                )}

                <div className="product-rating">
                    <span className="rating-stars">
                        {'⭐'.repeat(Math.round(product.rating))}
                        {'☆'.repeat(5 - Math.round(product.rating))}
                    </span>
                    <span className="rating-count">
                        {product.rating.toFixed(1)} ({product.reviewCount})
                    </span>
                </div>

                <div className="product-price-section">
                    <div className="price-group">
                        <span className="current-price">
                            {formatPrice(product.discountPrice || product.price)}
                        </span>
                        {product.discountPrice && product.discountPrice < product.price && (
                            <span className="original-price">
                                {formatPrice(product.price)}
                            </span>
                        )}
                    </div>

                    {isCustomer() && product.stockQuantity > 0 && (
                        <button
                            className="btn btn-primary btn-sm add-to-cart-btn"
                            onClick={handleAddToCart}
                        >
                            🛒 Add to Cart
                        </button>
                    )}
                </div>
            </div>
        </div>
    );
};

export default ProductCard;
