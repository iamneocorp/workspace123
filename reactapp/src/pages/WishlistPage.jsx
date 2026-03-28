import React, { useState, useEffect, useContext } from 'react';
import { useNavigate } from 'react-router-dom';
import { wishlistService } from '../api/wishlistService';
import { productService } from '../api/productService';
import { CartContext } from '../context/CartContext';
import { AuthContext } from '../context/AuthContext';
import { toast } from 'react-toastify';
import './WishlistPage.css';

const WishlistPage = () => {
    const [wishlistItems, setWishlistItems] = useState([]);
    const [products, setProducts] = useState({});
    const [loading, setLoading] = useState(true);
    const { user } = useContext(AuthContext);
    const { addToCart } = useContext(CartContext);
    const navigate = useNavigate();

    useEffect(() => {
        fetchWishlist();
    }, [user]);

    const fetchWishlist = async () => {
        if (!user) return;

        try {
            setLoading(true);
            const data = await wishlistService.getWishlist(user.id);
            setWishlistItems(data || []);

            // Fetch product details for each wishlist item
            const productPromises = data.map(item =>
                productService.getProductById(item.productId).catch(err => null)
            );
            const productData = await Promise.all(productPromises);

            // Create a map of productId to product data
            const productMap = {};
            productData.forEach((product, index) => {
                if (product) {
                    productMap[data[index].productId] = product;
                }
            });
            setProducts(productMap);
        } catch (error) {
            console.error('Failed to fetch wishlist:', error);
            setWishlistItems([]);
        } finally {
            setLoading(false);
        }
    };

    const handleRemove = async (item) => {
        try {
            await wishlistService.removeFromWishlist(user.id, item.productId);
            toast.success('Removed from wishlist');
            fetchWishlist();
        } catch (error) {
            toast.error('Failed to remove from wishlist');
        }
    };

    const handleMoveToCart = async (item) => {
        const product = products[item.productId];
        if (!product) {
            toast.error('Product not found');
            return;
        }

        if (product.stockQuantity === 0) {
            toast.error('Product is out of stock');
            return;
        }

        try {
            const price = product.discountPrice || product.price;
            await addToCart(product.id, 1, price);
            // Optionally remove from wishlist after adding to cart
            await wishlistService.removeFromWishlist(user.id, item.productId);
            fetchWishlist();
        } catch (error) {
            // Error already handled in CartContext
        }
    };

    const handleClearWishlist = async () => {
        if (window.confirm('Are you sure you want to clear your entire wishlist?')) {
            try {
                await wishlistService.clearWishlist(user.id);
                toast.success('Wishlist cleared');
                fetchWishlist();
            } catch (error) {
                toast.error('Failed to clear wishlist');
            }
        }
    };

    const renderStars = (rating) => {
        return (
            <span className="rating-stars">
                {'⭐'.repeat(Math.round(rating))}
                {'☆'.repeat(5 - Math.round(rating))}
            </span>
        );
    };

    if (loading) {
        return (
            <div className="loading-spinner">
                <div className="spinner"></div>
            </div>
        );
    }

    return (
        <div className="wishlist-page">
            <div className="wishlist-container">
                {/* Header */}
                <div className="wishlist-header glass">
                    <div>
                        <h1>❤️ My Wishlist</h1>
                        <p>{wishlistItems.length} item(s) in your wishlist</p>
                    </div>
                    {wishlistItems.length > 0 && (
                        <button onClick={handleClearWishlist} className="btn btn-danger">
                            Clear Wishlist
                        </button>
                    )}
                </div>

                {/* Content */}
                {wishlistItems.length === 0 ? (
                    <div className="empty-wishlist glass">
                        <div className="empty-icon">💔</div>
                        <h2>Your Wishlist is Empty</h2>
                        <p>Save your favorite items to your wishlist</p>
                        <button onClick={() => navigate('/shop')} className="btn btn-primary btn-large">
                            Browse Products
                        </button>
                    </div>
                ) : (
                    <div className="wishlist-grid">
                        {wishlistItems.map((item) => {
                            const product = products[item.productId];

                            if (!product) {
                                return (
                                    <div key={item.id} className="wishlist-item glass">
                                        <div className="loading-product">Loading product...</div>
                                    </div>
                                );
                            }

                            return (
                                <div key={item.id} className="wishlist-item glass">
                                    <div className="item-image-container">
                                        {product.imageUrl ? (
                                            <img
                                                src={product.imageUrl}
                                                alt={product.name}
                                                className="item-image"
                                                onClick={() => navigate(`/product/${product.id}`)}
                                            />
                                        ) : (
                                            <div className="item-placeholder">📦</div>
                                        )}
                                        {product.discountPrice && product.discountPrice < product.price && (
                                            <span className="discount-badge">SALE</span>
                                        )}
                                        {product.stockQuantity === 0 && (
                                            <span className="stock-badge out-of-stock">Out of Stock</span>
                                        )}
                                    </div>

                                    <div className="item-details">
                                        <h3
                                            className="item-name"
                                            onClick={() => navigate(`/product/${product.id}`)}
                                        >
                                            {product.name}
                                        </h3>

                                        {product.description && (
                                            <p className="item-description">
                                                {product.description.substring(0, 100)}
                                                {product.description.length > 100 ? '...' : ''}
                                            </p>
                                        )}

                                        <div className="item-rating">
                                            {renderStars(product.rating)}
                                            <span className="rating-count">
                                                {product.rating.toFixed(1)} ({product.reviewCount})
                                            </span>
                                        </div>

                                        <div className="item-price">
                                            <span className="current-price">
                                                ${(product.discountPrice || product.price).toFixed(2)}
                                            </span>
                                            {product.discountPrice && product.discountPrice < product.price && (
                                                <span className="original-price">
                                                    ${product.price.toFixed(2)}
                                                </span>
                                            )}
                                        </div>

                                        <div className="item-actions">
                                            <button
                                                onClick={() => handleMoveToCart(item)}
                                                disabled={product.stockQuantity === 0}
                                                className="btn btn-primary btn-block"
                                            >
                                                {product.stockQuantity === 0 ? 'Out of Stock' : '🛒 Move to Cart'}
                                            </button>
                                            <button
                                                onClick={() => handleRemove(item)}
                                                className="btn btn-danger btn-block"
                                            >
                                                💔 Remove
                                            </button>
                                        </div>

                                        <div className="item-date">
                                            Added: {new Date(item.createdAt).toLocaleDateString()}
                                        </div>
                                    </div>
                                </div>
                            );
                        })}
                    </div>
                )}
            </div>
        </div>
    );
};

export default WishlistPage;
