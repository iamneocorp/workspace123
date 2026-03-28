using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CommonLibrary.Models;
using dotnetapp.Services;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(IReviewService reviewService, ILogger<ReviewController> logger)
        {
            _reviewService = reviewService;
            _logger = logger;
        }

        // GET: api/Review
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews()
        {
            try
            {
                var reviews = await _reviewService.GetAllReviewsAsync();
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reviews");
                return StatusCode(500, "Internal server error while retrieving reviews");
            }
        }

        // GET: api/Review/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Review>> GetReview(long id)
        {
            try
            {
                var review = await _reviewService.GetReviewByIdAsync(id);

                if (review == null)
                {
                    return NotFound(new { message = $"Review with ID {id} not found" });
                }

                return Ok(review);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving review with ID {Id}", id);
                return StatusCode(500, "Internal server error while retrieving review");
            }
        }

        // GET: api/Review/product/5
        [HttpGet("product/{productId}")]
        public async Task<ActionResult<IEnumerable<Review>>> GetProductReviews(long productId)
        {
            try
            {
                var reviews = await _reviewService.GetProductReviewsAsync(productId);
                return Ok(reviews);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reviews for product {ProductId}", productId);
                return StatusCode(500, "Internal server error while retrieving product reviews");
            }
        }

        // GET: api/Review/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Review>>> GetUserReviews(long userId)
        {
            try
            {
                var reviews = await _reviewService.GetUserReviewsAsync(userId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reviews for user {UserId}", userId);
                return StatusCode(500, "Internal server error while retrieving user reviews");
            }
        }

        // GET: api/Review/product/5/stats
        [HttpGet("product/{productId}/stats")]
        public async Task<ActionResult> GetProductReviewStats(long productId)
        {
            try
            {
                var stats = await _reviewService.GetProductReviewStatsAsync(productId);
                return Ok(stats);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving review stats for product {ProductId}", productId);
                return StatusCode(500, "Internal server error while retrieving review stats");
            }
        }

        // POST: api/Review
        [HttpPost]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public async Task<ActionResult<Review>> CreateReview([FromBody] Review review)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var created = await _reviewService.CreateReviewAsync(review);
                return CreatedAtAction(nameof(GetReview), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating review");
                return StatusCode(500, "Internal server error while creating review");
            }
        }

        // PUT: api/Review/5
        [HttpPut("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public async Task<IActionResult> UpdateReview(long id, [FromBody] Review review)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updated = await _reviewService.UpdateReviewAsync(id, review);
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            // catch (UnauthorizedAccessException ex)
            // {
            //     return Forbid();
            // }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating review with ID {Id}", id);
                return StatusCode(500, $"Internal server error while updating review {ex}");
            }
        }

        // DELETE: api/Review/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public async Task<IActionResult> DeleteReview(long id)
        {
            try
            {
                await _reviewService.DeleteReviewAsync(id);
                return Ok(new { message = "Review deleted successfully", deletedId = id });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting review with ID {Id}", id);
                return StatusCode(500, "Internal server error while deleting review");
            }
        }

        // DELETE: api/Review/product/5/user/10
        [HttpDelete("product/{productId}/user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public async Task<IActionResult> DeleteUserProductReview(long productId, long userId)
        {
            try
            {
                await _reviewService.DeleteUserProductReviewAsync(productId, userId);
                return Ok(new { message = "Review deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting review for product {ProductId} by user {UserId}", productId, userId);
                return StatusCode(500, "Internal server error while deleting review");
            }
        }
    }
}
