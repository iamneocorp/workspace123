import React, { useState, useEffect } from 'react';
import { categoryService } from '../../api/categoryService';
import { toast } from 'react-toastify';
import '../admin/ProductManagement.css';

const CategoryManagement = () => {
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showForm, setShowForm] = useState(false);
    const [editingCategory, setEditingCategory] = useState(null);

    const [formData, setFormData] = useState({
        id: '',
        name: '',
        description: '',
        imageUrl: '',
    });

    useEffect(() => {
        fetchCategories();
    }, []);

    const fetchCategories = async () => {
        try {
            setLoading(true);
            const data = await categoryService.getAllCategories();
            setCategories(data || []);
        } catch (error) {
            console.error('Failed to fetch categories:', error);
            toast.error('Failed to load categories');
        } finally {
            setLoading(false);
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);

        try {
            if (editingCategory) {
                await categoryService.updateCategory(editingCategory.id, formData);
                toast.success('Category updated successfully!');
            } else {
                await categoryService.createCategory(formData);
                toast.success('Category created successfully!');
            }

            handleCancel();
            fetchCategories();
        } catch (error) {
            console.error('Failed to save category:', error);
            toast.error(error.response?.data?.error || 'Failed to save category');
        } finally {
            setLoading(false);
        }
    };

    const handleEdit = (category) => {
        setEditingCategory(category);
        setFormData({
            id: category.id,
            name: category.name,
            description: category.description || '',
            imageUrl: category.imageUrl || '',
        });
        setShowForm(true);
    };

    const handleDelete = async (id) => {
        if (window.confirm('Are you sure you want to delete this category? This may affect associated products.')) {
            try {
                await categoryService.deleteCategory(id);
                toast.success('Category deleted successfully!');
                fetchCategories();
            } catch (error) {
                toast.error('Failed to delete category');
            }
        }
    };

    const handleCancel = () => {
        setShowForm(false);
        setEditingCategory(null);
        setFormData({
            id:'',
            name: '',
            description: '',
            imageUrl: '',
        });
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: value,
        }));
    };

    return (
        <div className="product-management">
            <div className="management-header glass">
                <h2>🏷️ Category Management</h2>
                <button
                    onClick={() => {
                        handleCancel();
                        setShowForm(!showForm);
                    }}
                    className="btn btn-primary"
                >
                    {showForm ? 'Cancel' : '+ Add Category'}
                </button>
            </div>

            {showForm && (
                <div className="product-form glass">
                    <h3>{editingCategory ? 'Edit Category' : 'Add New Category'}</h3>

                    <form onSubmit={handleSubmit}>
                        <div className="form-group">
                            <label className="form-label">Category Name *</label>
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

                        <div className="form-actions">
                            <button type="submit" className="btn btn-primary btn-large" disabled={loading}>
                                {loading ? 'Saving...' : editingCategory ? 'Update Category' : 'Create Category'}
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
                                    <th>Description</th>
                                    <th>Created</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                {categories.length === 0 ? (
                                    <tr>
                                        <td colSpan="6" style={{ textAlign: 'center', padding: '40px' }}>
                                            No categories found. Click "Add Category" to create one!
                                        </td>
                                    </tr>
                                ) : (
                                    categories.map(category => (
                                        <tr key={category.id}>
                                            <td>{category.id}</td>
                                            <td>
                                                {category.imageUrl ? (
                                                    <img src={category.imageUrl} alt={category.name} className="table-image" />
                                                ) : (
                                                    <div className="table-placeholder">🏷️</div>
                                                )}
                                            </td>
                                            <td><strong>{category.name}</strong></td>
                                            <td>
                                                {category.description ? (
                                                    category.description.substring(0, 60) + (category.description.length > 60 ? '...' : '')
                                                ) : (
                                                    <em>No description</em>
                                                )}
                                            </td>
                                            <td>{new Date(category.createdAt).toLocaleDateString()}</td>
                                            <td>
                                                <div className="action-buttons">
                                                    <button
                                                        onClick={() => handleEdit(category)}
                                                        className="btn btn-sm btn-secondary"
                                                        title="Edit"
                                                    >
                                                        ✏️
                                                    </button>
                                                    <button
                                                        onClick={() => handleDelete(category.id)}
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

export default CategoryManagement;
