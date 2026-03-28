import React, { useState, useEffect, useContext } from 'react';
import { productService } from '../../api/productService';
import { categoryService } from '../../api/categoryService';
import { AuthContext } from '../../context/AuthContext';
import { notificationService } from '../../api/notificationService';
import { toast } from 'react-toastify';
import './ProductManagement.css';

const ProductManagement = () => {
    const { user } = useContext(AuthContext);
    const [products, setProducts] = useState([]);
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showForm, setShowForm] = useState(false);
    const [editingProduct, setEditingProduct] = useState(null);

    const [formData, setFormData] = useState({
        id: '',
        name: '',
        description: '',
        price: '',
        discountPrice: '',
        categoryId: '',
        stockQuantity: '',
        imageUrl: '',
        isActive: true,
        sellerId: '',
    });

    useEffect(() => {
        fetchProducts();
        fetchCategories();
    }, []);

    const fetchProducts = async () => {
        try {
            setLoading(true);
            const data = await productService.getProducts(1, 1000);
            setProducts(data.data || data || []);
        } catch (error) {
            console.error('Failed to fetch products:', error);
            toast.error('Failed to load products');
        } finally {
            setLoading(false);
        }
    };

    const fetchCategories = async () => {
        try {
            const data = await categoryService.getAllCategories();
            setCategories(data || []);
        } catch (error) {
            console.error('Failed to fetch categories:', error);
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);

        try {
            const productData = {
                ...formData,
                price: parseFloat(formData.price),
                discountPrice: formData.discountPrice ? parseFloat(formData.discountPrice) : null,
                categoryId: parseInt(formData.categoryId),
                stockQuantity: parseInt(formData.stockQuantity),
                sellerId: user?.id || parseInt(formData.sellerId), // Use logged-in user's ID
            };

            if (editingProduct) {
                await productService.updateProduct(editingProduct.id, productData);
                toast.success('Product updated successfully!');
            } else {
                // remove id from productData
                delete productData.id;
                const newProduct = await productService.createProduct(productData);
                toast.success('Product created successfully!');

                // Create notification for seller
                try {
                    await notificationService.createNotification({
                        userId: user.id,
                        type: 'PRODUCT',
                        title: 'Product Added',
                        message: `Your product "${productData.name}" has been added successfully!`,
                        isRead: false
                    });
                } catch (notifError) {
                    console.error('Failed to create product notification:', notifError);
                }
            }

            handleCancel();
            fetchProducts();
        } catch (error) {
            console.error('Failed to save product:', error);
            toast.error(error.response?.data?.error || 'Failed to save product');
        } finally {
            setLoading(false);
        }
    };

    const handleEdit = (product) => {
        setEditingProduct(product);
        setFormData({
            id: product.id,
            name: product.name,
            description: product.description || '',
            price: product.price.toString(),
            discountPrice: product.discountPrice ? product.discountPrice.toString() : '',
            categoryId: product.categoryId.toString(),
            stockQuantity: product.stockQuantity.toString(),
            imageUrl: product.imageUrl || '',
            isActive: product.isActive,
            sellerId: product.sellerId,
        });
        setShowForm(true);
    };

    const handleDelete = async (id) => {
        if (window.confirm('Are you sure you want to delete this product?')) {
            try {
                await productService.deleteProduct(id);
                toast.success('Product deleted successfully!');
                fetchProducts();
            } catch (error) {
                toast.error('Failed to delete product');
            }
        }
    };

    const handleToggleActive = async (product) => {
        try {
            if (product.isActive) {
                await productService.deactivateProduct(product.id);
                toast.success('Product deactivated');
            } else {
                await productService.activateProduct(product.id);
                toast.success('Product activated');
            }
            fetchProducts();
        } catch (error) {
            toast.error('Failed to update product status');
        }
    };

    const handleUpdateStock = async (id) => {
        const newStock = prompt('Enter new stock quantity:');
        if (newStock !== null && !isNaN(newStock)) {
            try {
                await productService.updateStock(id, parseInt(newStock));
                toast.success('Stock updated successfully!');
                fetchProducts();
            } catch (error) {
                toast.error('Failed to update stock');
            }
        }
    };

    const handleCancel = () => {
        setShowForm(false);
        setEditingProduct(null);
        setFormData({
            id: '',
            name: '',
            description: '',
            price: '',
            discountPrice: '',
            categoryId: '',
            stockQuantity: '',
            imageUrl: '',
            isActive: true,
            sellerId: '',
        });
    };

    const handleChange = (e) => {
        const { name, value, type, checked } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: type === 'checkbox' ? checked : value,
        }));
    };

    return (
        <div className="product-management">
            <div className="management-header glass">
                <h2>📦 Product Management</h2>
                <button
                    onClick={() => {
                        handleCancel();
                        setShowForm(!showForm);
                    }}
                    className="btn btn-primary"
                >
                    {showForm ? 'Cancel' : '+ Add Product'}
                </button>
            </div>

            {showForm && (
                <div className="product-form glass">
                    <h3>{editingProduct ? 'Edit Product' : 'Add New Product'}</h3>

                    <form onSubmit={handleSubmit}>
                        <div className="form-row">
                            <div className="form-group">
                                <label className="form-label">Product Name *</label>
                                <input
                                    type="text"
                                    name="name"
                                    className="form-control"
                                    value={formData.name}
                                    onChange={handleChange}
                                    required
                                    maxLength={200}
                                />
                            </div>

                            <div className="form-group">
                                <label className="form-label">Category *</label>
                                <select
                                    name="categoryId"
                                    className="form-control"
                                    value={formData.categoryId}
                                    onChange={handleChange}
                                    required
                                >
                                    <option value="">Select Category</option>
                                    {categories.map(cat => (
                                        <option key={cat.id} value={cat.id}>
                                            {cat.name}
                                        </option>
                                    ))}
                                </select>
                            </div>
                        </div>

                        <div className="form-group">
                            <label className="form-label">Description</label>
                            <textarea
                                name="description"
                                className="form-control"
                                value={formData.description}
                                onChange={handleChange}
                                rows="3"
                                maxLength={1000}
                            />
                        </div>

                        <div className="form-row">
                            <div className="form-group">
                                <label className="form-label">Price *</label>
                                <input
                                    type="number"
                                    name="price"
                                    className="form-control"
                                    value={formData.price}
                                    onChange={handleChange}
                                    required
                                    min="0"
                                    step="0.01"
                                />
                            </div>

                            <div className="form-group">
                                <label className="form-label">Discount Price</label>
                                <input
                                    type="number"
                                    name="discountPrice"
                                    className="form-control"
                                    value={formData.discountPrice}
                                    onChange={handleChange}
                                    min="0"
                                    step="0.01"
                                />
                            </div>

                            <div className="form-group">
                                <label className="form-label">Stock Quantity *</label>
                                <input
                                    type="number"
                                    name="stockQuantity"
                                    className="form-control"
                                    value={formData.stockQuantity}
                                    onChange={handleChange}
                                    required
                                    min="0"
                                />
                            </div>
                        </div>

                        {/* Show Seller ID for admin view only (read-only) */}
                        {formData.sellerId && (
                            <div className="form-group">
                                <label className="form-label">Seller ID (Auto-assigned)</label>
                                <input
                                    type="number"
                                    className="form-control"
                                    value={user?.id || formData.sellerId}
                                    disabled
                                    style={{ backgroundColor: '#f5f5f5', cursor: 'not-allowed' }}
                                />
                            </div>
                        )}



                        <div className="form-group">
                            <label className="form-label">Image URL</label>
                            <input
                                type="url"
                                name="imageUrl"
                                className="form-control"
                                value={formData.imageUrl}
                                onChange={handleChange}
                                placeholder="https://example.com/image.jpg"
                            />
                            {formData.imageUrl && (
                                <div className="image-preview">
                                    <img src={formData.imageUrl} alt="Preview" onError={(e) => e.target.style.display = 'none'} />
                                </div>
                            )}
                        </div>

                        <div className="form-group">
                            <label className="checkbox-label">
                                <input
                                    type="checkbox"
                                    name="isActive"
                                    checked={formData.isActive}
                                    onChange={handleChange}
                                />
                                Active Product
                            </label>
                        </div>

                        <div className="form-actions">
                            <button type="submit" className="btn btn-primary btn-large" disabled={loading}>
                                {loading ? 'Saving...' : editingProduct ? 'Update Product' : 'Create Product'}
                            </button>
                            <button type="button" onClick={handleCancel} className="btn btn-secondary btn-large">
                                Cancel
                            </button>
                        </div>
                    </form>
                </div>
            )}

            {loading && !showForm ? (
                <div className="loading-spinner"><div className="spinner"></div></div>
            ) : (
                <div className="products-table glass">
                    <div className="table-container">
                        <table>
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Image</th>
                                    <th>Name</th>
                                    <th>Category</th>
                                    <th>Price</th>
                                    <th>Stock</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                {products.length === 0 ? (
                                    <tr>
                                        <td colSpan="8" style={{ textAlign: 'center', padding: '40px' }}>
                                            No products found. Click "Add Product" to create one!
                                        </td>
                                    </tr>
                                ) : (
                                    products.map(product => (
                                        <tr key={product.id}>
                                            <td>{product.id}</td>
                                            <td>
                                                {product.imageUrl ? (
                                                    <img src={product.imageUrl} alt={product.name} className="table-image" />
                                                ) : (
                                                    <div className="table-placeholder">📦</div>
                                                )}
                                            </td>
                                            <td><strong>{product.name}</strong></td>
                                            <td>{categories.find(c => c.id === product.categoryId)?.name || 'N/A'}</td>
                                            <td>
                                                ${product.discountPrice ? (
                                                    <>
                                                        <span className="discount">{product.discountPrice.toFixed(2)}</span>
                                                        <br />
                                                        <small className="original">${product.price.toFixed(2)}</small>
                                                    </>
                                                ) : (
                                                    product.price.toFixed(2)
                                                )}
                                            </td>
                                            <td>
                                                <span className={product.stockQuantity === 0 ? 'text-danger' : ''}>
                                                    {product.stockQuantity}
                                                </span>
                                            </td>
                                            <td>
                                                <span className={`badge ${product.isActive ? 'badge-success' : 'badge-danger'}`}>
                                                    {product.isActive ? 'Active' : 'Inactive'}
                                                </span>
                                            </td>
                                            <td>
                                                <div className="action-buttons">
                                                    <button
                                                        onClick={() => handleEdit(product)}
                                                        className="btn btn-sm btn-secondary"
                                                        title="Edit"
                                                    >
                                                        ✏️
                                                    </button>
                                                    <button
                                                        onClick={() => handleUpdateStock(product.id)}
                                                        className="btn btn-sm btn-primary"
                                                        title="Update Stock"
                                                    >
                                                        📊
                                                    </button>
                                                    <button
                                                        onClick={() => handleToggleActive(product)}
                                                        className={`btn btn-sm ${product.isActive ? 'btn-warning' : 'btn-success'}`}
                                                        title={product.isActive ? 'Deactivate' : 'Activate'}
                                                    >
                                                        {product.isActive ? '👁️' : '✓'}
                                                    </button>
                                                    <button
                                                        onClick={() => handleDelete(product.id)}
                                                        className="btn btn-sm btn-danger"
                                                        title="Delete"
                                                    >
                                                        🗑️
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

export default ProductManagement;
