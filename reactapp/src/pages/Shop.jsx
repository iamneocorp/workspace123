import React, { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { productService } from '../api/productService';
import { categoryService } from '../api/categoryService';
import ProductCard from '../components/product/ProductCard';
import './Shop.css';

const Shop = () => {
    const [searchParams, setSearchParams] = useSearchParams();
    const [products, setProducts] = useState([]);
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(true);
    const [totalProducts, setTotalProducts] = useState(0);

    // Filters
    const [filters, setFilters] = useState({
        name: searchParams.get('search') || '',
        categoryId: searchParams.get('category') || '',
        minPrice: searchParams.get('minPrice') || '',
        maxPrice: searchParams.get('maxPrice') || '',
        isActive: true,
    });

    // Pagination
    const [currentPage, setCurrentPage] = useState(1);
    const [pageSize] = useState(12);

    useEffect(() => {
        fetchCategories();
    }, []);

    useEffect(() => {
        fetchProducts();
    }, [currentPage, filters]);

    const fetchCategories = async () => {
        try {
            const data = await categoryService.getAllCategories();
            setCategories(data);
        } catch (error) {
            console.error('Failed to fetch categories:', error);
        }
    };

    const fetchProducts = async () => {
        setLoading(true);
        try {
            let data;

            // If filters are applied, use search
            if (filters.name || filters.minPrice || filters.maxPrice || filters.categoryId) {
                const searchFilters = {
                    name: filters.name || undefined,
                    minPrice: filters.minPrice ? parseFloat(filters.minPrice) : undefined,
                    maxPrice: filters.maxPrice ? parseFloat(filters.maxPrice) : undefined,
                    isActive: filters.isActive,
                };

                if (filters.categoryId) {
                    data = await productService.getProductsByCategory(filters.categoryId);
                    setTotalProducts(data.length);
                } else {
                    data = await productService.searchProducts(searchFilters);
                    setTotalProducts(data.length);
                }

                // Manual pagination for search results
                const startIdx = (currentPage - 1) * pageSize;
                const endIdx = startIdx + pageSize;
                setProducts(data.slice(startIdx, endIdx));
            } else {
                // Use paginated endpoint
                const response = await productService.getProducts(currentPage, pageSize);
                setProducts(response.data || response);
                setTotalProducts(response.totalCount || response.data?.length || 0);
            }
        } catch (error) {
            console.error('Failed to fetch products:', error);
            setProducts([]);
        } finally {
            setLoading(false);
        }
    };

    const handleFilterChange = (e) => {
        const { name, value } = e.target;
        setFilters(prev => ({ ...prev, [name]: value }));
        setCurrentPage(1); // Reset to first page
    };

    const handleSearch = (e) => {
        e.preventDefault();
        fetchProducts();
    };

    const clearFilters = () => {
        setFilters({
            name: '',
            categoryId: '',
            minPrice: '',
            maxPrice: '',
            isActive: true,
        });
        setCurrentPage(1);
        setSearchParams({});
    };

    const totalPages = Math.ceil(totalProducts / pageSize);

    return (
        <div className="shop-page">
            <div className="shop-container">
                {/* Sidebar Filters */}
                <aside className="shop-sidebar glass">
                    <h3 className="filter-title">🔍 Filters</h3>

                    <form onSubmit={handleSearch} className="filters-form">
                        {/* Search */}
                        <div className="filter-group">
                            <label className="filter-label">Search Products</label>
                            <input
                                type="text"
                                name="name"
                                className="form-control"
                                placeholder="Search by name..."
                                value={filters.name}
                                onChange={handleFilterChange}
                            />
                        </div>

                        {/* Category Filter */}
                        <div className="filter-group">
                            <label className="filter-label">Category</label>
                            <select
                                name="categoryId"
                                className="form-control"
                                value={filters.categoryId}
                                onChange={handleFilterChange}
                            >
                                <option value="">All Categories</option>
                                {categories.map(cat => (
                                    <option key={cat.id} value={cat.id}>
                                        {cat.name}
                                    </option>
                                ))}
                            </select>
                        </div>

                        {/* Price Range */}
                        <div className="filter-group">
                            <label className="filter-label">Price Range</label>
                            <div className="price-inputs">
                                <input
                                    type="number"
                                    name="minPrice"
                                    className="form-control"
                                    placeholder="Min"
                                    value={filters.minPrice}
                                    onChange={handleFilterChange}
                                    min="0"
                                    step="0.01"
                                />
                                <span className="price-separator">to</span>
                                <input
                                    type="number"
                                    name="maxPrice"
                                    className="form-control"
                                    placeholder="Max"
                                    value={filters.maxPrice}
                                    onChange={handleFilterChange}
                                    min="0"
                                    step="0.01"
                                />
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary btn-block">
                            Apply Filters
                        </button>
                        <button type="button" onClick={clearFilters} className="btn btn-secondary btn-block">
                            Clear Filters
                        </button>
                    </form>
                </aside>

                {/* Products Grid */}
                <main className="shop-main">
                    <div className="shop-header">
                        <h1>Shop All Products</h1>
                        <p className="products-count">
                            {loading ? 'Loading...' : `${totalProducts} products found`}
                        </p>
                    </div>

                    {loading ? (
                        <div className="loading-spinner">
                            <div className="spinner"></div>
                        </div>
                    ) : products.length === 0 ? (
                        <div className="no-products card">
                            <h3>😕 No products found</h3>
                            <p>Try adjusting your filters or search terms</p>
                            <button onClick={clearFilters} className="btn btn-primary">
                                Clear Filters
                            </button>
                        </div>
                    ) : (
                        <>
                            <div className="products-grid grid-3">
                                {products.map(product => (
                                    <ProductCard key={product.id} product={product} />
                                ))}
                            </div>

                            {/* Pagination */}
                            {totalPages > 1 && (
                                <div className="pagination">
                                    <button
                                        className="btn btn-secondary"
                                        onClick={() => setCurrentPage(prev => Math.max(1, prev - 1))}
                                        disabled={currentPage === 1}
                                    >
                                        ← Previous
                                    </button>

                                    <div className="page-numbers">
                                        {Array.from({ length: totalPages }, (_, i) => i + 1).map(page => (
                                            <button
                                                key={page}
                                                className={`page-btn ${currentPage === page ? 'active' : ''}`}
                                                onClick={() => setCurrentPage(page)}
                                            >
                                                {page}
                                            </button>
                                        ))}
                                    </div>

                                    <button
                                        className="btn btn-secondary"
                                        onClick={() => setCurrentPage(prev => Math.min(totalPages, prev + 1))}
                                        disabled={currentPage === totalPages}
                                    >
                                        Next →
                                    </button>
                                </div>
                            )}
                        </>
                    )}
                </main>
            </div>
        </div>
    );
};

export default Shop;
