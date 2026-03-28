// Review API Check with methods
using CommonLibrary.Models;
using dotnetapp.Data;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Linq;
using System.Reflection;
// using dotnetapp.Services;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.Extensions.Logging;


namespace dotnetapp.Week7Day1
{
    [TestFixture]
    public class Week7Day1Tests
    {

        private AppDbContext _context; 
        private HttpClient _httpClient;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;
            _context = new AppDbContext(options);
           
             _httpClient = new HttpClient();
             _httpClient.BaseAddress = new Uri("http://localhost:8080");

        }

        [TearDown]
        public void TearDown()
        {
             _context.Dispose();
        }

        public void ClearDatabase()
        {
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
        }

        // Test CreateReviewAsync method
        [Test]
        public async Task Week7_Day1_CreateReviewAsync_Creates_Review_Successfully()
        {
            ClearDatabase();

            // Create a category
            var category = new Category();
            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Electronics" },
                { "Description", "Electronic items" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            foreach (var kvp in categoryData)
            {
                var propertyInfo = typeof(Category).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(category, kvp.Value);
                }
            }
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Create a product
            var productData = new Dictionary<string, object>
            {
                { "Name", "Laptop" },
                { "Description", "High-performance laptop" },
                { "Price", 999.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 50 },
                { "IsActive", true },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var product = new Product();
            foreach (var kvp in productData)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product, kvp.Value);
                }
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Create review data
            var reviewData = new Dictionary<string, object>
            {
                { "ProductId", product.Id },
                { "UserId", 1 },
                { "Rating", 5 },
                { "Comment", "Excellent product!" }
            };

            var review = new Review();
            foreach (var kvp in reviewData)
            {
                var propertyInfo = typeof(Review).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(review, kvp.Value);
                }
            }

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ReviewService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the CreateReviewAsync method
            MethodInfo createReviewMethod = serviceType.GetMethod("CreateReviewAsync");

            if (createReviewMethod != null)
            {
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the CreateReviewAsync method
                object[] parameters = { review };
                var createdReview = await (Task<Review>)createReviewMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(createdReview);
                Assert.AreEqual(5, createdReview.Rating);
                Assert.AreEqual("Excellent product!", createdReview.Comment);

                // Verify it's saved in database
                var savedReview = await _context.Reviews.FirstOrDefaultAsync(r => r.Comment == "Excellent product!");
                Assert.IsNotNull(savedReview);
                Assert.AreEqual(5, savedReview.Rating);
            }
            else
            {
                Assert.Fail("Method 'CreateReviewAsync' not found.");
            }
        }

        // Test GetReviewByIdAsync method
        [Test]
        public async Task Week7_Day1_GetReviewByIdAsync_Fetches_Review_By_Id_Successfully()
        {
            ClearDatabase();

            // Create a category
            var category = new Category
            {
                Name = "Books",
                Description = "Books and literature",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Create a product
            var product = new Product
            {
                Name = "Programming Book",
                Description = "Learn C# programming",
                Price = 49.99m,
                CategoryId = category.Id,
                StockQuantity = 100,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var reviewData = new Dictionary<string, object>
            {
                { "ProductId", product.Id },
                { "UserId", 1 },
                { "Rating", 4 },
                { "Comment", "Great book for beginners" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var review = new Review();
            foreach (var kvp in reviewData)
            {
                var propertyInfo = typeof(Review).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(review, kvp.Value);
                }
            }

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            long reviewId = review.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ReviewService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetReviewByIdAsync method
            MethodInfo getReviewByIdMethod = serviceType.GetMethod("GetReviewByIdAsync");

            if (getReviewByIdMethod != null)
            {
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the GetReviewByIdAsync method
                object[] parameters = { reviewId };
                var retrievedReview = await (Task<Review>)getReviewByIdMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(retrievedReview);
                Assert.AreEqual("Great book for beginners", retrievedReview.Comment);
                Assert.AreEqual(4, retrievedReview.Rating);
            }
            else
            {
                Assert.Fail("Method 'GetReviewByIdAsync' not found.");
            }
        }

        // Test UpdateReviewAsync method
        // [Test]
        // public async Task Week7_Day1_UpdateReviewAsync_Updates_Review_Successfully()
        // {
        //     ClearDatabase();

        //     // Create a category
        //     var category = new Category
        //     {
        //         Name = "Gadgets",
        //         Description = "Tech gadgets",
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };
        //     _context.Categories.Add(category);
        //     await _context.SaveChangesAsync();

        //     // Create a product
        //     var product = new Product
        //     {
        //         Name = "Smartphone",
        //         Description = "Latest smartphone",
        //         Price = 699.99m,
        //         CategoryId = category.Id,
        //         StockQuantity = 30,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };
        //     _context.Products.Add(product);
        //     await _context.SaveChangesAsync();

        //     var reviewData = new Dictionary<string, object>
        //     {
        //         { "ProductId", product.Id },
        //         { "UserId", 1 },
        //         { "Rating", 3 },
        //         { "Comment", "Average phone" },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     var review = new Review();
        //     foreach (var kvp in reviewData)
        //     {
        //         var propertyInfo = typeof(Review).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(review, kvp.Value);
        //         }
        //     }

        //     _context.Reviews.Add(review);
        //     await _context.SaveChangesAsync();

        //     long reviewId = review.Id;

        //     // Update the review
        //     review.Rating = 5;
        //     review.Comment = "Actually, amazing phone!";

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.ReviewService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the UpdateReviewAsync method
        //     MethodInfo updateReviewMethod = serviceType.GetMethod("UpdateReviewAsync");

        //     if (updateReviewMethod != null)
        //     {
        //         var service = Activator.CreateInstance(serviceType, _context);

        //         // Invoke the UpdateReviewAsync method
        //         object[] parameters = { reviewId, review };
        //         var updatedReview = await (Task<Review>)updateReviewMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(updatedReview);
        //         Assert.AreEqual(5, updatedReview.Rating);
        //         Assert.AreEqual("Actually, amazing phone!", updatedReview.Comment);

        //         // Verify it's updated in database
        //         var savedReview = await _context.Reviews.FindAsync(reviewId);
        //         Assert.IsNotNull(savedReview);
        //         Assert.AreEqual("Actually, amazing phone!", savedReview.Comment);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'UpdateReviewAsync' not found.");
        //     }
        // }

        // Test DeleteReviewAsync method
        [Test]
        public async Task Week7_Day1_DeleteReviewAsync_Deletes_Review_Successfully()
        {
            ClearDatabase();

            // Create a category
            var category = new Category
            {
                Name = "Toys",
                Description = "Toys for kids",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Create a product
            var product = new Product
            {
                Name = "Action Figure",
                Description = "Superhero action figure",
                Price = 19.99m,
                CategoryId = category.Id,
                StockQuantity = 200,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var reviewData = new Dictionary<string, object>
            {
                { "ProductId", product.Id },
                { "UserId", 1 },
                { "Rating", 2 },
                { "Comment", "Not satisfied" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var review = new Review();
            foreach (var kvp in reviewData)
            {
                var propertyInfo = typeof(Review).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(review, kvp.Value);
                }
            }

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            long reviewId = review.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ReviewService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the DeleteReviewAsync method
            MethodInfo deleteReviewMethod = serviceType.GetMethod("DeleteReviewAsync");

            if (deleteReviewMethod != null)
            {
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the DeleteReviewAsync method
                object[] parameters = { reviewId };
                var result = await (Task<bool>)deleteReviewMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsTrue(result);

                // Verify it's deleted from database
                var deletedReview = await _context.Reviews.FindAsync(reviewId);
                Assert.IsNull(deletedReview);
            }
            else
            {
                Assert.Fail("Method 'DeleteReviewAsync' not found.");
            }
        }

        // Test GetAllReviewsAsync method
        [Test]
        public async Task Week7_Day1_GetAllReviewsAsync_Fetches_All_Reviews_Successfully()
        {
            ClearDatabase();

            // Create a category
            var category = new Category
            {
                Name = "Electronics",
                Description = "Electronic devices",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Create a product
            var product = new Product
            {
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse",
                Price = 29.99m,
                CategoryId = category.Id,
                StockQuantity = 150,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Create test reviews
            var review1 = new Review
            {
                ProductId = product.Id,
                UserId = 1,
                Rating = 5,
                Comment = "Perfect mouse!",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var review2 = new Review
            {
                ProductId = product.Id,
                UserId = 2,
                Rating = 4,
                Comment = "Good value",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review1);
            _context.Reviews.Add(review2);
            await _context.SaveChangesAsync();

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ReviewService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetAllReviewsAsync method
            MethodInfo getAllReviewsMethod = serviceType.GetMethod("GetAllReviewsAsync");

            if (getAllReviewsMethod != null)
            {
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the GetAllReviewsAsync method
                var allReviews = await (Task<IEnumerable<Review>>)getAllReviewsMethod.Invoke(service, null);

                // Assertions
                Assert.IsNotNull(allReviews);
                Assert.AreEqual(2, allReviews.Count());
                Assert.IsTrue(allReviews.Any(r => r.Comment == "Perfect mouse!"));
                Assert.IsTrue(allReviews.Any(r => r.Comment == "Good value"));
            }
            else
            {
                Assert.Fail("Method 'GetAllReviewsAsync' not found.");
            }
        }

        // Test GetProductReviewsAsync method
        [Test]
        public async Task Week7_Day1_GetProductReviewsAsync_Fetches_Product_Reviews_Successfully()
        {
            ClearDatabase();

            // Create a category
            var category = new Category
            {
                Name = "Sports",
                Description = "Sports equipment",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Create a product
            var product = new Product
            {
                Name = "Tennis Racket",
                Description = "Professional tennis racket",
                Price = 149.99m,
                CategoryId = category.Id,
                StockQuantity = 40,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Create test reviews for this product
            var review1 = new Review
            {
                ProductId = product.Id,
                UserId = 1,
                Rating = 5,
                Comment = "Excellent racket!",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var review2 = new Review
            {
                ProductId = product.Id,
                UserId = 2,
                Rating = 4,
                Comment = "Very good quality",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review1);
            _context.Reviews.Add(review2);
            await _context.SaveChangesAsync();

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ReviewService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetProductReviewsAsync method
            MethodInfo getProductReviewsMethod = serviceType.GetMethod("GetProductReviewsAsync");

            if (getProductReviewsMethod != null)
            {
                var service = Activator.CreateInstance(serviceType, _context);

                // Get reviews for the product
                object[] parameters = { product.Id };
                var productReviews = await (Task<IEnumerable<Review>>)getProductReviewsMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(productReviews);
                Assert.AreEqual(2, productReviews.Count());
                Assert.IsTrue(productReviews.All(r => r.ProductId == product.Id));
            }
            else
            {
                Assert.Fail("Method 'GetProductReviewsAsync' not found.");
            }
        }

        // Test GetUserReviewsAsync method
        // [Test]
        // public async Task Week7_Day1_GetUserReviewsAsync_Fetches_User_Reviews_Successfully()
        // {
        //     ClearDatabase();

        //     // Create a category
        //     var category = new Category
        //     {
        //         Name = "Clothing",
        //         Description = "Apparel and clothing",
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };
        //     _context.Categories.Add(category);
        //     await _context.SaveChangesAsync();

        //     // Create products
        //     var product1 = new Product
        //     {
        //         Name = "T-Shirt",
        //         Description = "Cotton T-Shirt",
        //         Price = 19.99m,
        //         CategoryId = category.Id,
        //         StockQuantity = 100,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     var product2 = new Product
        //     {
        //         Name = "Jeans",
        //         Description = "Denim jeans",
        //         Price = 49.99m,
        //         CategoryId = category.Id,
        //         StockQuantity = 75,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Products.Add(product1);
        //     _context.Products.Add(product2);
        //     await _context.SaveChangesAsync();

        //     long userId = 42;

        //     // Create test reviews by the same user
        //     var review1 = new Review
        //     {
        //         ProductId = product1.Id,
        //         UserId = userId,
        //         Rating = 5,
        //         Comment = "Great T-shirt!",
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     var review2 = new Review
        //     {
        //         ProductId = product2.Id,
        //         UserId = userId,
        //         Rating = 4,
        //         Comment = "Nice jeans",
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Reviews.Add(review1);
        //     _context.Reviews.Add(review2);
        //     await _context.SaveChangesAsync();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.ReviewService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the GetUserReviewsAsync method
        //     MethodInfo getUserReviewsMethod = serviceType.GetMethod("GetUserReviewsAsync");

        //     if (getUserReviewsMethod != null)
        //     {
        //         var service = Activator.CreateInstance(serviceType, _context);

        //         // Get reviews by user
        //         object[] parameters = { userId };
        //         var userReviews = await (Task<IEnumerable<Review>>)getUserReviewsMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(userReviews);
        //         Assert.AreEqual(2, userReviews.Count());
        //         Assert.IsTrue(userReviews.All(r => r.UserId == userId));
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'GetUserReviewsAsync' not found.");
        //     }
        // }

        // Test GetProductReviewStatsAsync method
        // [Test]
        // public async Task Week7_Day1_GetProductReviewStatsAsync_Calculates_Stats_Successfully()
        // {
        //     ClearDatabase();

        //     // Create a category
        //     var category = new Category
        //     {
        //         Name = "Accessories",
        //         Description = "Product accessories",
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };
        //     _context.Categories.Add(category);
        //     await _context.SaveChangesAsync();

        //     // Create a product
        //     var product = new Product
        //     {
        //         Name = "Phone Case",
        //         Description = "Protective phone case",
        //         Price = 14.99m,
        //         CategoryId = category.Id,
        //         StockQuantity = 200,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };
        //     _context.Products.Add(product);
        //     await _context.SaveChangesAsync();

        //     // Create test reviews with different ratings
        //     var review1 = new Review { ProductId = product.Id, UserId = 1, Rating = 5, Comment = "Excellent", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        //     var review2 = new Review { ProductId = product.Id, UserId = 2, Rating = 4, Comment = "Good", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        //     var review3 = new Review { ProductId = product.Id, UserId = 3, Rating = 5, Comment = "Perfect", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };

        //     _context.Reviews.Add(review1);
        //     _context.Reviews.Add(review2);
        //     _context.Reviews.Add(review3);
        //     await _context.SaveChangesAsync();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.ReviewService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the GetProductReviewStatsAsync method
        //     MethodInfo getStatsMethod = serviceType.GetMethod("GetProductReviewStatsAsync");

        //     if (getStatsMethod != null)
        //     {
        //         var service = Activator.CreateInstance(serviceType, _context);

        //         // Get stats
        //         object[] parameters = { product.Id };
        //         var stats = await (Task<object>)getStatsMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(stats);
                
        //         // Use reflection to get properties from the anonymous object
        //         var totalReviews = stats.GetType().GetProperty("totalReviews")?.GetValue(stats);
        //         var averageRating = stats.GetType().GetProperty("averageRating")?.GetValue(stats);

        //         Assert.AreEqual(3, totalReviews);
        //         Assert.AreEqual(4.67, averageRating);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'GetProductReviewStatsAsync' not found.");
        //     }
        // }

        // Test DeleteUserProductReviewAsync method
        [Test]
        public async Task Week7_Day1_DeleteUserProductReviewAsync_Deletes_Review_Successfully()
        {
            ClearDatabase();

            // Create a category
            var category = new Category
            {
                Name = "Home",
                Description = "Home products",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Create a product
            var product = new Product
            {
                Name = "Coffee Maker",
                Description = "Automatic coffee maker",
                Price = 79.99m,
                CategoryId = category.Id,
                StockQuantity = 25,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            long userId = 100;

            var review = new Review
            {
                ProductId = product.Id,
                UserId = userId,
                Rating = 3,
                Comment = "Average coffee maker",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ReviewService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the DeleteUserProductReviewAsync method
            MethodInfo deleteUserProductReviewMethod = serviceType.GetMethod("DeleteUserProductReviewAsync");

            if (deleteUserProductReviewMethod != null)
            {
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the DeleteUserProductReviewAsync method
                object[] parameters = { product.Id, userId };
                var result = await (Task<bool>)deleteUserProductReviewMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsTrue(result);

                // Verify it's deleted from database
                var deletedReview = await _context.Reviews.FirstOrDefaultAsync(r => r.ProductId == product.Id && r.UserId == userId);
                Assert.IsNull(deletedReview);
            }
            else
            {
                Assert.Fail("Method 'DeleteUserProductReviewAsync' not found.");
            }
        }

    }
}