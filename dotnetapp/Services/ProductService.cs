using dotnetapp.Data;
using CommonLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnetapp.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        // private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext context
        // , ILogger<ProductService> logger
        )
        {
            _context = context;
            // _logger = logger;
        }

        public async Task<object> GetProductsAsync(int pageNumber, int pageSize, long? userId = null, string? userRole = null)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 1001)
            {
                throw new ArgumentException("Invalid pagination parameters");
            }

            var query = _context.Products.AsQueryable();

            // Filter products for sellers - they should only see their own products
            if (userRole == "SELLER" && userId.HasValue)
            {
                query = query.Where(p => p.SellerId == userId.Value);
            }

            var totalProducts = await query.CountAsync();
            var products = await query
                .OrderBy(p => p.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new
            {
                totalCount = totalProducts,
                pageNumber = pageNumber,
                pageSize = pageSize,
                totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize),
                data = products
            };
        }

        public async Task<Product> GetProductByIdAsync(long id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(long categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {categoryId} not found");
            }

            return await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string? name, decimal? minPrice, decimal? maxPrice, bool? isActive)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p => p.Name.Contains(name) || 
                                       (p.Description != null && p.Description.Contains(name)));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(p => p.IsActive == isActive.Value);
            }

            return await query
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count)
        {
            if (count < 1 || count > 50)
            {
                throw new ArgumentException("Count must be between 1 and 50");
            }

            return await _context.Products
                .Where(p => p.IsActive && p.Rating >= 4.0)
                .OrderByDescending(p => p.Rating)
                .ThenByDescending(p => p.ReviewCount)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            // Validate category exists
            var category = await _context.Categories.FindAsync(product.CategoryId);
            if (category == null)
            {
                throw new InvalidOperationException($"Category with ID {product.CategoryId} does not exist");
            }

            // Validate price
            if (product.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than 0");
            }

            if (product.DiscountPrice.HasValue && product.DiscountPrice >= product.Price)
            {
                throw new ArgumentException("Discount price must be less than regular price");
            }

            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            product.Rating = 0.0;
            product.ReviewCount = 0;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> UpdateProductAsync(long id, Product product)
        {
            if (id != product.Id)
            {
                throw new ArgumentException("ID mismatch");
            }

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found");
            }

            // Validate category exists
            var category = await _context.Categories.FindAsync(product.CategoryId);
            if (category == null)
            {
                throw new InvalidOperationException($"Category with ID {product.CategoryId} does not exist");
            }

            // Validate price
            if (product.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than 0");
            }

            if (product.DiscountPrice.HasValue && product.DiscountPrice >= product.Price)
            {
                throw new ArgumentException("Discount price must be less than regular price");
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.DiscountPrice = product.DiscountPrice;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.IsActive = product.IsActive;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<Product> UpdateProductStockAsync(long id, int stockQuantity)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found");
            }

            if (stockQuantity < 0)
            {
                throw new ArgumentException("Stock quantity cannot be negative");
            }

            product.StockQuantity = stockQuantity;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> ActivateProductAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found");
            }

            product.IsActive = true;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> DeactivateProductAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found");
            }

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> DeleteProductAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found");
            }

            // Check if any reviews exist for this product
            var hasReviews = await _context.Reviews.AnyAsync(r => r.ProductId == id);
            if (hasReviews)
            {
                throw new InvalidOperationException("Cannot delete product because it has associated reviews");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
