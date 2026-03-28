import React, { useState, useEffect, useContext } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { productService } from '../api/productService';
import { reviewService } from '../api/reviewService';
import { notificationService } from '../api/notificationService';
import { wishlistService } from '../api/wishlistService';
import { CartContext } from '../context/CartContext';
import { AuthContext } from '../context/AuthContext';
import { toast } from 'react-toastify';
import './ProductPage.css';

const ProductPage = () => {
    const { id } = useParams();
    const navigate = useNavigate();
    const [product, setProduct] = useState(null);
    const [reviews, setReviews] = useState([]);
    const [reviewStats, setReviewStats] = useState(null);
    const [loading, setLoading] = useState(true);
    const [quantity, setQuantity] = useState(1);
    const [inWishlist, setInWishlist] = useState(false);

    const { addToCart } = useContext(CartContext);
    const { user, isCustomer } = useContext(AuthContext);

    // Review form
    const [showReviewForm, setShowReviewForm] = useState(false);
    const [editingReview, setEditingReview] = useState(null);
    const [reviewForm, setReviewForm] = useState({
        rating: 5,
        comment: '',
    });

    useEffect(() => {
        fetchProductData();
    }, [id]);

    useEffect(() => {
        if (user && isCustomer() && product) {
            checkWishlist();
        }
    }, [user, product]);

    const fetchProductData = async () => {
        try {
            setLoading(true);
            const [productData, reviewsData] = await Promise.all([
                productService.getProductById(id),
                reviewService.getProductReviews(id),
            ]);

            setProduct(productData);
            setReviews(reviewsData);

            // Try to fetch review stats
            try {
                const stats = await reviewService.getProductReviewStats(id);
                setReviewStats(stats);
            } catch (error) {
                console.log('Review stats not available');
            }
        } catch (error) {
            console.error('Failed to fetch product:', error);
            toast.error('Product not found');
            navigate('/shop');
        } finally {
            setLoading(false);
        }
    };

    const checkWishlist = async () => {
        try {
            const response = await wishlistService.checkProductInWishlist(user.id, product.id);
            setInWishlist(response.exists);
        } catch (error) {
            console.error('Failed to check wishlist:', error);
        }
    };

    const handleAddToCart = async () => {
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
            await addToCart(product.id, quantity, price);
        } catch (error) {
            // Error already handled in CartContext
        }
    };

    const handleToggleWishlist = async () => {
        if (!user) {
            toast.info('Please login to manage wishlist');
            navigate('/login');
            return;
        }

        try {
            if (inWishlist) {
                await wishlistService.removeFromWishlist(user.id, product.id);
                setInWishlist(false);
                toast.success('Removed from wishlist');
            } else {
                await wishlistService.addToWishlist({
                    userId: user.id,
                    productId: product.id,
                });
                setInWishlist(true);
                toast.success('Added to wishlist');
            }
        } catch (error) {
            toast.error('Failed to update wishlist');
        }
    };

    const handleSubmitReview = async (e) => {
        e.preventDefault();

        if (!user) {
            toast.info('Please login to write a review');
            navigate('/login');
            return;
        }

        try {
            if (editingReview) {
                // Update existing review
                await reviewService.updateReview(editingReview.id, {
                    rating: reviewForm.rating,
                    comment: reviewForm.comment,
                });
                toast.success('Review updated successfully!');
            } else {
                // Create new review
                await reviewService.createReview({
                    productId: parseInt(id),
                    userId: user.id,
                    rating: reviewForm.rating,
                    comment: reviewForm.comment,
                });
                toast.success('Review submitted successfully!');
                // Notify seller about new review
                if (product && product.sellerId) {
                    try {
                        const stars = '⭐'.repeat(reviewForm.rating);
                        await notificationService.createNotification({
                            userId: product.sellerId,
                            type: 'REVIEW',
                            title: 'New Review Received',
                            message: `New ${stars} review on "${product.name}"`,
                            isRead: false
                        });
                    } catch (notifError) {
                        console.error('Failed to create review notification:', notifError);
                    }
                }
            }

            setShowReviewForm(false);
            setEditingReview(null);
            setReviewForm({ rating: 5, comment: '' });
            fetchProductData(); // Refresh reviews
        } catch (error) {
            toast.error(error.response?.data?.message || 'Failed to submit review');
        }
    };

    const handleEditReview = (review) => {
        setEditingReview(review);
        setReviewForm({
            rating: review.rating,
            comment: review.comment,
        });
        setShowReviewForm(true);
    };

    const handleDeleteReview = async (reviewId) => {
        if (!window.confirm('Are you sure you want to delete this review?')) {
            return;
        }

        try {
            await reviewService.deleteReview(reviewId);
            toast.success('Review deleted successfully!');
            fetchProductData(); // Refresh reviews
        } catch (error) {
            toast.error('Failed to delete review');
        }
    };

    const handleCancelEdit = () => {
        setShowReviewForm(false);
        setEditingReview(null);
        setReviewForm({ rating: 5, comment: '' });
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

    if (!product) {
        return null;
    }

    return (
        <div className="product-page">
            <div className="product-container">
                {/* Product Details */}
                <div className="product-detail-section glass">
                    <div className="product-images">
                        {product.imageUrl ? (
                            <img src={product.imageUrl} alt={product.name} className="main-product-image" />
                        ) : (
                            <div className="product-image-placeholder">
                                <span>📦</span>
                            </div>
                        )}
                    </div>

                    <div className="product-details">
                        <h1 className="product-title">{product.name}</h1>

                        <div className="product-rating-section">
                            {renderStars(product.rating)}
                            <span className="rating-text">
                                {product.rating.toFixed(1)} ({product.reviewCount} reviews)
                            </span>
                        </div>

                        <div className="product-price">
                            <span className="current-price">
                                ${(product.discountPrice || product.price).toFixed(2)}
                            </span>
                            {product.discountPrice && product.discountPrice < product.price && (
                                <>
                                    <span className="original-price">${product.price.toFixed(2)}</span>
                                    <span className="discount-badge">
                                        Save ${(product.price - product.discountPrice).toFixed(2)}
                                    </span>
                                </>
                            )}
                        </div>

                        <div className="product-stock">
                            {product.stockQuantity > 0 ? (
                                <span className="in-stock">
                                    ✓ In Stock ({product.stockQuantity} available)
                                </span>
                            ) : (
                                <span className="out-of-stock">✗ Out of Stock</span>
                            )}
                        </div>

                        <div className="product-description">
                            <h3>Description</h3>
                            <p>{product.description || 'No description available.'}</p>
                        </div>

                        {isCustomer() && product.stockQuantity > 0 && (
                            <div className="product-actions">
                                <div className="quantity-selector">
                                    <label>Quantity:</label>
                                    <div className="quantity-controls">
                                        <button
                                            onClick={() => setQuantity(Math.max(1, quantity - 1))}
                                            className="quantity-btn"
                                        >
                                            −
                                        </button>
                                        <input
                                            type="number"
                                            min="1"
                                            max={product.stockQuantity}
                                            value={quantity}
                                            onChange={(e) => setQuantity(Math.max(1, Math.min(product.stockQuantity, parseInt(e.target.value) || 1)))}
                                            className="quantity-input"
                                        />
                                        <button
                                            onClick={() => setQuantity(Math.min(product.stockQuantity, quantity + 1))}
                                            className="quantity-btn"
                                        >
                                            +
                                        </button>
                                    </div>
                                </div>

                                <div className="action-buttons">
                                    <button onClick={handleAddToCart} className="btn btn-primary btn-large">
                                        🛒 Add to Cart
                                    </button>
                                    <button
                                        onClick={handleToggleWishlist}
                                        className={`btn ${inWishlist ? 'btn-danger' : 'btn-secondary'} btn-large`}
                                    >
                                        {inWishlist ? '💔 Remove from Wishlist' : '❤️ Add to Wishlist'}
                                    </button>
                                </div>
                            </div>
                        )}
                    </div>
                </div>

                {/* Reviews Section */}
                <div className="reviews-section glass">
                    <div className="reviews-header">
                        <h2>Customer Reviews</h2>
                        {isCustomer() && !editingReview && (
                            <button
                                onClick={() => setShowReviewForm(!showReviewForm)}
                                className="btn btn-primary"
                            >
                                {showReviewForm ? 'Cancel' : '✍️ Write a Review'}
                            </button>
                        )}
                    </div>

                    {/* Review Form */}
                    {showReviewForm && (
                        <form onSubmit={handleSubmitReview} className="review-form card">
                            <h3>{editingReview ? '✏️ Edit Your Review' : '✍️ Write Your Review'}</h3>
                            <div className="form-group">
                                <label>Rating</label>
                                <div className="star-selector">
                                    {[1, 2, 3, 4, 5].map(star => (
                                        <button
                                            key={star}
                                            type="button"
                                            className={`star-btn ${reviewForm.rating >= star ? 'active' : ''}`}
                                            onClick={() => setReviewForm({ ...reviewForm, rating: star })}
                                        >
                                            {reviewForm.rating >= star ? '⭐' : '☆'}
                                        </button>
                                    ))}
                                </div>
                            </div>
                            <div className="form-group">
                                <label>Your Review</label>
                                <textarea
                                    className="form-control"
                                    rows="4"
                                    placeholder="Share your experience with this product..."
                                    value={reviewForm.comment}
                                    onChange={(e) => setReviewForm({ ...reviewForm, comment: e.target.value })}
                                    required
                                />
                            </div>
                            <div className="form-actions">
                                <button type="submit" className="btn btn-primary">
                                    {editingReview ? 'Update Review' : 'Submit Review'}
                                </button>
                                <button type="button" onClick={handleCancelEdit} className="btn btn-secondary">
                                    Cancel
                                </button>
                            </div>
                        </form>
                    )}

                    {/* Reviews List */}
                    <div className="reviews-list">
                        {reviews.length === 0 ? (
                            <div className="no-reviews">
                                <p>No reviews yet. Be the first to review this product!</p>
                            </div>
                        ) : (
                            reviews.map((review) => (
                                <div key={review.id} className="review-card card">
                                    <div className="review-header">
                                        <div className="review-header-left">
                                            {renderStars(review.rating)}
                                            <span className="review-date">
                                                {new Date(review.createdAt).toLocaleDateString()}
                                            </span>
                                        </div>
                                        {/* Show edit/delete buttons only for user's own reviews */}
                                        {user && review.userId === user.id && (
                                            <div className="review-actions">
                                                <button
                                                    onClick={() => handleEditReview(review)}
                                                    className="btn-icon btn-edit"
                                                    title="Edit review"
                                                >
                                                    ✏️
                                                </button>
                                                <button
                                                    onClick={() => handleDeleteReview(review.id)}
                                                    className="btn-icon btn-delete"
                                                    title="Delete review"
                                                >
                                                    🗑️
                                                </button>
                                            </div>
                                        )}
                                    </div>
                                    <p className="review-comment">{review.comment}</p>
                                </div>
                            ))
                        )}
                    </div>
                </div>
            </div>
        </div>
    );
};

export default ProductPage;
