import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { productService } from '../api/productService';
import { categoryService } from '../api/categoryService';
import ProductCard from '../components/product/ProductCard';
import './Home.css';

const Home = () => {
    const [featuredProducts, setFeaturedProducts] = useState([]);
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchData();
    }, []);

    const fetchData = async () => {
        try {
            const [products, cats] = await Promise.all([
                productService.getFeaturedProducts(8),
                categoryService.getAllCategories()
            ]);
            setFeaturedProducts(products);
            setCategories(cats.slice(0, 6));
        } catch (error) {
            console.error('Failed to fetch data:', error);
        } finally {
            setLoading(false);
        }
    };

    if (loading) {
        return (
            <div className="loading-spinner">
                <div className="spinner"></div>
            </div>
        );
    }

    return (
        <div className="home-page">
            {/* Hero Section */}
            <section className="hero-section">
                <div className="hero-content glass">
                    <h1 className="hero-title">Welcome to MarketPlace</h1>
                    <p className="hero-subtitle">
                        Discover amazing products at unbeatable prices
                    </p>
                    <div className="hero-buttons">
                        <Link to="/shop" className="btn btn-primary btn-large">
                            Start Shopping →
                        </Link>
                        <Link to="/register" className="btn btn-secondary btn-large">
                            Become a Seller
                        </Link>
                    </div>
                </div>
            </section>

            {/* Categories Section */}
            {categories.length > 0 && (
                <section className="categories-section">
                    <h2 className="section-title">Shop by Category</h2>
                    <div className="categories-grid">
                        {categories.map((category) => (
                            <Link
                                key={category.id}
                                to={`/shop?category=${category.id}`}
                                className="category-card card"
                            >
                                <div className="category-icon">
                                    {category.imageUrl ? (
                                        <img src={category.imageUrl} alt={category.name} />
                                    ) : (
                                        <span className="category-placeholder">📦</span>
                                    )}
                                </div>
                                <h3>{category.name}</h3>
                                <p>{category.description}</p>
                            </Link>
                        ))}
                    </div>
                </section>
            )}

            {/* Featured Products Section */}
            {featuredProducts.length > 0 && (
                <section className="featured-section">
                    <div className="section-header">
                        <h2 className="section-title">Featured Products</h2>
                        <Link to="/shop" className="view-all-link">
                            View All Products →
                        </Link>
                    </div>
                    <div className="products-grid grid-4">
                        {featuredProducts.map((product) => (
                            <ProductCard key={product.id} product={product} />
                        ))}
                    </div>
                </section>
            )}

            {/* Features Section */}
            <section className="features-section">
                <div className="features-grid">
                    <div className="feature-card card">
                        <div className="feature-icon">🚚</div>
                        <h3>Free Shipping</h3>
                        <p>On orders over $50</p>
                    </div>
                    <div className="feature-card card">
                        <div className="feature-icon">🔒</div>
                        <h3>Secure Payment</h3>
                        <p>100% secure transactions</p>
                    </div>
                    <div className="feature-card card">
                        <div className="feature-icon">↩️</div>
                        <h3>Easy Returns</h3>
                        <p>30-day return policy</p>
                    </div>
                    <div className="feature-card card">
                        <div className="feature-icon">💬</div>
                        <h3>24/7 Support</h3>
                        <p>Dedicated customer service</p>
                    </div>
                </div>
            </section>
        </div>
    );
};

export default Home;
