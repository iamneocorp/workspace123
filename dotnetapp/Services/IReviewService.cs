using CommonLibrary.Models;

namespace dotnetapp.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllReviewsAsync();
        Task<Review> GetReviewByIdAsync(long id);
        Task<IEnumerable<Review>> GetProductReviewsAsync(long productId);
        Task<IEnumerable<Review>> GetUserReviewsAsync(long userId);
        Task<object> GetProductReviewStatsAsync(long productId);
        Task<Review> CreateReviewAsync(Review review);
        Task<Review> UpdateReviewAsync(long id, Review review);
        Task<bool> DeleteReviewAsync(long id);
        Task<bool> DeleteUserProductReviewAsync(long productId, long userId);
    }
}
