using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CommonLibrary.Models;
using dotnetapp.Services;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        // private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService
        // , ILogger<ProductController> logger
        )
        {
            _productService = productService;
            // _logger = logger;
        }

        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                long? userId = null;
                string? userRole = null;

                // Extract user information from claims if user is authenticated
                if (User.Identity?.IsAuthenticated == true)
                {
                    // var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                    var userIdClaim = User.FindFirst("userId");
                    var roleClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Role);
                Console.WriteLine(userIdClaim);
                Console.WriteLine(roleClaim);
                    

                    if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long parsedUserId))
                    {
                        userId = parsedUserId;
                    }

                    if (roleClaim != null)
                    {
                        userRole = roleClaim.Value;
                    }
                }
                Console.WriteLine(userId);
                Console.WriteLine(userRole);

                var response = await _productService.GetProductsAsync(pageNumber, pageSize, userId, userRole);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error retrieving products");
                return StatusCode(500, "Internal server error while retrieving products");
            }
        }

        // GET: api/Product/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(long id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);

                if (product == null)
                {
                    return NotFound(new { message = $"Product with ID {id} not found" });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error retrieving product with ID {Id}", id);
                return StatusCode(500, "Internal server error while retrieving product");
            }
        }

        // GET: api/Product/category/5
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByCategory(long categoryId)
        {
            try
            {
                var products = await _productService.GetProductsByCategoryAsync(categoryId);
                return Ok(products);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error retrieving products for category {CategoryId}", categoryId);
                return StatusCode(500, "Internal server error while retrieving products by category");
            }
        }

        // GET: api/Product/search?name=laptop
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts(
            [FromQuery] string? name,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] bool? isActive)
        {
            try
            {
                var products = await _productService.SearchProductsAsync(name, minPrice, maxPrice, isActive);
                return Ok(products);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error searching products");
                return StatusCode(500, "Internal server error while searching products");
            }
        }

        // GET: api/Product/featured
        [HttpGet("featured")]
        public async Task<ActionResult<IEnumerable<Product>>> GetFeaturedProducts([FromQuery] int count = 10)
        {
            try
            {
                var products = await _productService.GetFeaturedProductsAsync(count);
                return Ok(products);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error retrieving featured products");
                return StatusCode(500, "Internal server error while retrieving featured products");
            }
        }

        // POST: api/Product
        [HttpPost]
        [Authorize(Roles = "ADMIN,SELLER")]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var created = await _productService.CreateProductAsync(product);
                return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error creating product");
                return StatusCode(500, "Internal server error while creating product");
            }
        }

        // PUT: api/Product/5
        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN,SELLER")]
        public async Task<IActionResult> UpdateProduct(long id, [FromBody] Product product)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updated = await _productService.UpdateProductAsync(id, product);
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error updating product with ID {Id}", id);
                return StatusCode(500, "Internal server error while updating product");
            }
        }

        // PATCH: api/Product/5/stock
        [HttpPatch("{id}/stock")]
        [Authorize(Roles = "ADMIN,SELLER")]
        public async Task<IActionResult> UpdateProductStock(long id, [FromBody] int stockQuantity)
        {
            try
            {
                var product = await _productService.UpdateProductStockAsync(id, stockQuantity);
                return Ok(new { message = "Stock updated successfully", product });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error updating stock for product with ID {Id}", id);
                return StatusCode(500, "Internal server error while updating product stock");
            }
        }

        // PATCH: api/Product/5/activate
        [HttpPatch("{id}/activate")]
        [Authorize(Roles = "ADMIN,SELLER")]
        public async Task<IActionResult> ActivateProduct(long id)
        {
            try
            {
                var product = await _productService.ActivateProductAsync(id);
                return Ok(new { message = "Product activated successfully", product });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error activating product with ID {Id}", id);
                return StatusCode(500, "Internal server error while activating product");
            }
        }

        // PATCH: api/Product/5/deactivate
        [HttpPatch("{id}/deactivate")]
        [Authorize(Roles = "ADMIN,SELLER")]
        public async Task<IActionResult> DeactivateProduct(long id)
        {
            try
            {
                var product = await _productService.DeactivateProductAsync(id);
                return Ok(new { message = "Product deactivated successfully", product });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error deactivating product with ID {Id}", id);
                return StatusCode(500, "Internal server error while deactivating product");
            }
        }

        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> DeleteProduct(long id)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
                return Ok(new { message = "Product deleted successfully", deletedId = id });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error deleting product with ID {Id}", id);
                return StatusCode(500, "Internal server error while deleting product");
            }
        }
    }
}
