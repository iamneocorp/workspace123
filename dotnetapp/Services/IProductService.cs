using CommonLibrary.Models;

namespace dotnetapp.Services
{
    public interface IProductService
    {
        Task<object> GetProductsAsync(int pageNumber, int pageSize, long? userId = null, string? userRole = null);
        Task<Product> GetProductByIdAsync(long id);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(long categoryId);
        Task<IEnumerable<Product>> SearchProductsAsync(string? name, decimal? minPrice, decimal? maxPrice, bool? isActive);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count);
        Task<Product> CreateProductAsync(Product product);
        Task<Product> UpdateProductAsync(long id, Product product);
        Task<Product> UpdateProductStockAsync(long id, int stockQuantity);
        Task<Product> ActivateProductAsync(long id);
        Task<Product> DeactivateProductAsync(long id);
        Task<bool> DeleteProductAsync(long id);
    }
}
