// Review API Endpoint Tests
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
using System.Collections.Generic;


namespace dotnetapp.Week8Day1
{
    [TestFixture]
    public class Week8Day1Tests
    {
        private AppDbContext _context; 
        private HttpClient _httpClient;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;
            _context = new AppDbContext(options);
           
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:8075");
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

        // Helper method to get customer token
        private async Task<string> GetCustomerToken()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string username = $"customer_{uniqueId}";
            string email = $"customer{uniqueId}@example.com";
            string password = "Customer@123";

            var registerBody = new
            {
                Username = username,
                Password = password,
                Email = email,
                FirstName = "Customer",
                LastName = "User",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER = 2
            };
            await _httpClient.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient.PostAsync("/api/auth/login", 
                new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            return loginData?.token;
        }

        // Helper method to get seller token
        private async Task<string> GetSellerToken()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string username = $"seller_{uniqueId}";
            string email = $"seller{uniqueId}@example.com";
            string password = "Seller@123";

            var registerBody = new
            {
                Username = username,
                Password = password,
                Email = email,
                FirstName = "Seller",
                LastName = "User",
                Phone = "1234567890",
                Role = 1  // UserRole.SELLER = 1
            };
            await _httpClient.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient.PostAsync("/api/auth/login", 
                new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            return loginData?.token;
        }

        // Helper method to create a category
        private async Task<long> CreateCategoryAsync(string token)
        {
            var categoryBody = new
            {
                Name = $"Test Category {Guid.NewGuid()}",
                Description = "Test category",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/category.jpg"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(categoryBody), Encoding.UTF8, "application/json");
            
            var response = await _httpClient.SendAsync(request);
            
            if (response.StatusCode == HttpStatusCode.Created)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                dynamic createdCategory = JsonConvert.DeserializeObject(responseString);
                return (long)createdCategory.id;
            }
            
            return 1;
        }

        // Helper method to create a product
        private async Task<long> CreateProductAsync(string token, long categoryId)
        {
            var productBody = new
            {
                Name = $"Test Product {Guid.NewGuid()}",
                Description = "Test product for reviews",
                Price = 99.99,
                StockQuantity = 100,
                CategoryId = categoryId,
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/product.jpg"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(productBody), Encoding.UTF8, "application/json");
            
            var response = await _httpClient.SendAsync(request);
            
            if (response.StatusCode == HttpStatusCode.Created)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                dynamic createdProduct = JsonConvert.DeserializeObject(responseString);
                return (long)createdProduct.id;
            }
            
            return 1;
        }

        // ========================= GET ALL REVIEWS TESTS =========================
        
      [Test, Order(1)]
        public async Task Week8_Day1_GetReviews_Returns_200_WithReviews()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("/api/Review");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetReviews should return 200 OK");
            
            var reviews = JsonConvert.DeserializeObject<List<object>>(responseString);
            Assert.IsNotNull(reviews, "Response should be a valid JSON array");
        }

        // ========================= GET REVIEW BY ID TESTS =========================

        [Test, Order(2)]
        public async Task Week8_Day1_GetReview_ValidId_Returns_200()
        {
            // Create customer, seller, category, product, and review
            string customerToken = await GetCustomerToken();
            string sellerToken = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            var reviewBody = new
            {
                ProductId = productId,
                UserId = 1,
                Rating = 5,
                Comment = "Great product!"
            };

            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Review");
            createRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            createRequest.Content = new StringContent(JsonConvert.SerializeObject(reviewBody), Encoding.UTF8, "application/json");
            var createResponse = await _httpClient.SendAsync(createRequest);
            
            if (createResponse.StatusCode == HttpStatusCode.Created)
            {
                string createResponseString = await createResponse.Content.ReadAsStringAsync();
                dynamic createdReview = JsonConvert.DeserializeObject(createResponseString);
                long reviewId = createdReview.id;

                HttpResponseMessage response = await _httpClient.GetAsync($"/api/Review/{reviewId}");
                
                string responseString = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetReview with valid ID should return 200 OK");
            }
            else
            {
                Assert.Inconclusive("Could not create review for test");
            }
        }

        // ========================= GET PRODUCT REVIEWS TESTS =========================

        [Test, Order(3)]
        public async Task Week8_Day1_GetProductReviews_ValidId_Returns_200()
        {
            long productId = 1;
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/Review/product/{productId}");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetProductReviews should return 200 OK");
        }

        // ========================= GET USER REVIEWS TESTS =========================

        [Test, Order(4)]
        public async Task Week8_Day1_GetUserReviews_ValidId_Returns_200()
        {
            long userId = 1;
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/Review/user/{userId}");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetUserReviews should return 200 OK");
        }

        // ========================= GET PRODUCT REVIEW STATS TESTS =========================

        [Test, Order(5)]
        public async Task Week8_Day1_GetProductReviewStats_ValidId_Returns_200()
        {
            long productId = 1;
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/Review/product/{productId}/stats");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetProductReviewStats should return 200 OK");
        }

        // ========================= CREATE REVIEW TESTS =========================

        [Test, Order(6)]
        public async Task Week8_Day1_CreateReview_ValidData_Returns_201()
        {
            string customerToken = await GetCustomerToken();
            string sellerToken = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            var reviewBody = new
            {
                ProductId = productId,
                UserId = 1,
                Rating = 4,
                Comment = "Good product, would recommend!"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Review");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            request.Content = new StringContent(JsonConvert.SerializeObject(reviewBody), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "CreateReview with valid data should return 201 Created");
        }

        // [Test, Order(7)]
        // public async Task Week8_Day1_CreateReview_InvalidRating_Returns_400()
        // {
        //     string customerToken = await GetCustomerToken();
            
        //     var reviewBody = new
        //     {
        //         ProductId = 1,
        //         UserId = 1,
        //         Rating = 6,  // Invalid rating > 5
        //         Comment = "Invalid rating test"
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/Review");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(reviewBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateReview with invalid rating should return 400");
        // }

        // [Test, Order(8)]
        // public async Task Week8_Day1_CreateReview_MissingRating_Returns_400()
        // {
        //     string customerToken = await GetCustomerToken();
            
        //     var reviewBody = new
        //     {
        //         ProductId = 1,
        //         UserId = 1,
        //         Comment = "Missing rating"
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/Review");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(reviewBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateReview without rating should return 400");
        // }

        // ========================= UPDATE REVIEW TESTS =========================

        // [Test, Order(9)]
        // public async Task Week8_Day1_UpdateReview_ValidData_Returns_200()
        // {
        //     string customerToken = await GetCustomerToken();
        //     string sellerToken = await GetSellerToken();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);
            
        //     // Create review first
        //     var reviewBody = new
        //     {
        //         ProductId = productId,
        //         UserId = 1,
        //         Rating = 3,
        //         Comment = "Original review"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Review");
        //     createRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(reviewBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdReview = JsonConvert.DeserializeObject(createResponseString);
        //         long reviewId = createdReview.id;

        //         var updateBody = new
        //         {
        //             Id = reviewId,
        //             ProductId = productId,
        //             UserId = 1,
        //             Rating = 5,
        //             Comment = "Updated review - much better!"
        //         };

        //         var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/Review/{reviewId}");
        //         updateRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
        //         updateRequest.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
        //         HttpResponseMessage response = await _httpClient.SendAsync(updateRequest);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "UpdateReview should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create review for test");
        //     }
        // }

        // ========================= DELETE REVIEW TESTS =========================

        [Test, Order(10)]
        public async Task Week8_Day1_DeleteReview_ValidId_Returns_200()
        {
            string customerToken = await GetCustomerToken();
            string sellerToken = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            // Create review first
            var reviewBody = new
            {
                ProductId = productId,
                UserId = 1,
                Rating = 4,
                Comment = "To be deleted"
            };

            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Review");
            createRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            createRequest.Content = new StringContent(JsonConvert.SerializeObject(reviewBody), Encoding.UTF8, "application/json");
            var createResponse = await _httpClient.SendAsync(createRequest);
            
            if (createResponse.StatusCode == HttpStatusCode.Created)
            {
                string createResponseString = await createResponse.Content.ReadAsStringAsync();
                dynamic createdReview = JsonConvert.DeserializeObject(createResponseString);
                long reviewId = createdReview.id;

                var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/Review/{reviewId}");
                deleteRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
                HttpResponseMessage response = await _httpClient.SendAsync(deleteRequest);
                
                string responseString = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "DeleteReview should return 200 OK");
            }
            else
            {
                Assert.Inconclusive("Could not create review for test");
            }
        }

        // ========================= DELETE USER PRODUCT REVIEW TESTS =========================

        [Test, Order(11)]
        public async Task Week8_Day1_DeleteUserProductReview_ValidIds_Returns_200()
        {
            string customerToken = await GetCustomerToken();
            string sellerToken = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            long userId = 1;

            var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/Review/product/{productId}/user/{userId}");
            deleteRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(deleteRequest);
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            // This might return 404 if no review exists, or 200 if it does
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK).Or.EqualTo(HttpStatusCode.NotFound), 
                "DeleteUserProductReview should return 200 OK or 404 Not Found");
        }

    }
}
