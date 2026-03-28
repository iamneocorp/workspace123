using CommonLibrary.Models;

namespace dotnetapp.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category> GetCategoryByIdAsync(long id);
        Task<IEnumerable<Category>> SearchCategoriesAsync(string name);
        Task<Category> CreateCategoryAsync(Category category);
        Task<Category> UpdateCategoryAsync(long id, Category category);
        Task<bool> DeleteCategoryAsync(long id);
        Task<IEnumerable<Product>> GetCategoryProductsAsync(long id);
    }
}
