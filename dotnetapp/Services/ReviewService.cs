using dotnetapp.Data;
using CommonLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnetapp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _context;
        // private readonly ILogger<ReviewService> _logger;

        public ReviewService(AppDbContext context
        // , ILogger<ReviewService> logger
        )
        {
            _context = context;
            // _logger = logger;
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _context.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
        

        public async Task<Review> GetReviewByIdAsync(long id)
        {
            return await _context.Reviews.FindAsync(id);
        }

        public async Task<IEnumerable<Review>> GetProductReviewsAsync(long productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found");
            }

            return await _context.Reviews
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetUserReviewsAsync(long userId)
        {
            return await _context.Reviews
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<object> GetProductReviewStatsAsync(long productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found");
            }

            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId)
                .ToListAsync();

            if (!reviews.Any())
            {
                return new
                {
                    productId = productId,
                    totalReviews = 0,
                    averageRating = 0.0,
                    ratingDistribution = new Dictionary<int, int>
                    {
                        { 5, 0 }, { 4, 0 }, { 3, 0 }, { 2, 0 }, { 1, 0 }
                    }
                };
            }

            var ratingDistribution = reviews
                .GroupBy(r => r.Rating)
                .ToDictionary(g => g.Key, g => g.Count());

            // Fill missing ratings with 0
            for (int i = 1; i <= 5; i++)
            {
                if (!ratingDistribution.ContainsKey(i))
                {
                    ratingDistribution[i] = 0;
                }
            }

            return new
            {
                productId = productId,
                totalReviews = reviews.Count,
                averageRating = Math.Round(reviews.Average(r => r.Rating), 2),
                ratingDistribution = ratingDistribution.OrderByDescending(kvp => kvp.Key)
            };
        }

        public async Task<Review> CreateReviewAsync(Review review)
        {
            // Validate product exists
            var product = await _context.Products.FindAsync(review.ProductId);
            if (product == null)
            {
                throw new InvalidOperationException($"Product with ID {review.ProductId} does not exist");
            }

            // Validate rating range
            if (review.Rating < 1 || review.Rating > 5)
            {
                throw new ArgumentException("Rating must be between 1 and 5");
            }

            // Check if user has already reviewed this product
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == review.ProductId && r.UserId == review.UserId);

            if (existingReview != null)
            {
                throw new InvalidOperationException("You have already reviewed this product. Use PUT to update your review.");
            }

            review.CreatedAt = DateTime.UtcNow;
            review.UpdatedAt = DateTime.UtcNow;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            
            // Update product rating and review count after saving the new review
            await UpdateProductRatingAsync(review.ProductId);
            await _context.SaveChangesAsync();

            return review;
        }

        public async Task<Review> UpdateReviewAsync(long id, Review review)
        {
            if (id != review.Id)
            {
                throw new ArgumentException("ID mismatch");
            }

            var existingReview = await _context.Reviews.FindAsync(id);
            if (existingReview == null)
            {
                throw new KeyNotFoundException($"Review with ID {id} not found");
            }

            // Validate rating range
            if (review.Rating < 1 || review.Rating > 5)
            {
                throw new ArgumentException("Rating must be between 1 and 5");
            }

            // Check if user is the owner of the review
            if (existingReview.UserId != review.UserId)
            {
                throw new UnauthorizedAccessException("You can only update your own reviews");
            }

            existingReview.Rating = review.Rating;
            existingReview.Comment = review.Comment;
            existingReview.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            
            // Update product rating after saving the updated review
            await UpdateProductRatingAsync(existingReview.ProductId);
            await _context.SaveChangesAsync();

            return existingReview;
        }

        public async Task<bool> DeleteReviewAsync(long id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                throw new KeyNotFoundException($"Review with ID {id} not found");
            }

            var productId = review.ProductId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            
            // Update product rating and review count after deleting the review
            await UpdateProductRatingAsync(productId);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteUserProductReviewAsync(long productId, long userId)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);

            if (review == null)
            {
                throw new KeyNotFoundException($"Review not found for product {productId} by user {userId}");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            
            // Update product rating and review count after deleting the review
            await UpdateProductRatingAsync(productId);
            await _context.SaveChangesAsync();

            return true;
        }

        // Helper method to update product rating and review count
        private async Task UpdateProductRatingAsync(long productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                var reviews = await _context.Reviews
                    .Where(r => r.ProductId == productId)
                    .ToListAsync();

                if (reviews.Any())
                {
                    product.Rating = Math.Round(reviews.Average(r => r.Rating), 2);
                    product.ReviewCount = reviews.Count;
                }
                else
                {
                    product.Rating = 0.0;
                    product.ReviewCount = 0;
                }

                product.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
