// Product API Endpoint Tests
// using dotnetapp.Data;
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


namespace dotnetapp.Week7Day5
{
    [TestFixture]
    public class Week7Day5Tests
    {
        // private AppDbContext _context; 
        private HttpClient _httpClient;

        [SetUp]
        public void Setup()
        {
            // var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;
            // _context = new AppDbContext(options);
           
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:8075");
        }

        [TearDown]
        public void TearDown()
        {
            // _context.Dispose();
        }

        public void ClearDatabase()
        {
            // _context.Database.EnsureDeleted();
            // _context.Database.EnsureCreated();
        }

        // Helper method to get admin token
        private async Task<string> GetAdminToken()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string username = $"admin_{uniqueId}";
            string email = $"admin{uniqueId}@example.com";
            string password = "Admin@123";

            var registerBody = new
            {
                Username = username,
                Password = password,
                Email = email,
                FirstName = "Admin",
                LastName = "User",
                Phone = "1234567890",
                Role = 0  // UserRole.ADMIN = 0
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

        // Helper method to create a category and return its ID
        private async Task<long> CreateCategoryAsync(string token)
        {
            var categoryBody = new
            {
                Name = $"Test Category {Guid.NewGuid()}",
                Description = "Test category for products",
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
            
            return 1; // Fallback to default if creation fails
        }

        [Test, Order(1)]
        public async Task Week7_Day5_GetProducts_WithPagination_Returns_200()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("/api/Product?pageNumber=1&pageSize=10");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetProducts with pagination should return 200 OK");
        }

        // ========================= GET PRODUCT BY ID TESTS =========================

        // [Test, Order(2)]
        // public async Task Week7_Day5_GetProduct_ValidId_Returns_200()
        // {
        //     // First create a product
        //     string token = await GetSellerToken();
        //     long categoryId = await CreateCategoryAsync(token);
            
        //     var createBody = new
        //     {
        //         Name = $"Test Product {Guid.NewGuid()}",
        //         Description = "Test Description",
        //         Price = 99.99,
        //         StockQuantity = 100,
        //         CategoryId = categoryId,
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/product.jpg"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
        //     createRequest.Headers.Add("Authorization", $"Bearer {token}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdProduct = JsonConvert.DeserializeObject(createResponseString);
        //         long productId = createdProduct.id;

        //         HttpResponseMessage response = await _httpClient.GetAsync($"/api/Product/{productId}");
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetProduct with valid ID should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create product for test");
        //     }
        // }

        // [Test, Order(3)]
        // public async Task Week7_Day5_GetProduct_InvalidId_Returns_404()
        // {
        //     long nonExistentId = 999999;
        //     HttpResponseMessage response = await _httpClient.GetAsync($"/api/Product/{nonExistentId}");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "GetProduct with invalid ID should return 404 Not Found");
        // }

        // ========================= GET PRODUCTS BY CATEGORY TESTS =========================

        [Test, Order(4)]
        public async Task Week7_Day5_GetProductsByCategory_ValidId_Returns_200()
        {
            long categoryId = 1;
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/Product/category/{categoryId}");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetProductsByCategory should return 200 OK");
        }

        // [Test, Order(5)]
        // public async Task Week7_Day5_GetProductsByCategory_InvalidId_Returns_404()
        // {
        //     long nonExistentId = 999999;
        //     HttpResponseMessage response = await _httpClient.GetAsync($"/api/Product/category/{nonExistentId}");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "GetProductsByCategory with invalid ID should return 404");
        // }

        // ========================= SEARCH PRODUCTS TESTS =========================

        // [Test, Order(6)]
        // public async Task Week7_Day5_SearchProducts_WithValidName_Returns_200()
        // {
        //     string searchTerm = "laptop";
        //     HttpResponseMessage response = await _httpClient.GetAsync($"/api/Product/search?name={searchTerm}");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "SearchProducts should return 200 OK");
        // }

        

        // ========================= GET FEATURED PRODUCTS TESTS =========================

        // [Test, Order(7)]
        // public async Task Week7_Day5_GetFeaturedProducts_Returns_200()
        // {
        //     HttpResponseMessage response = await _httpClient.GetAsync("/api/Product/featured");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetFeaturedProducts should return 200 OK");
        // }

        // ========================= CREATE PRODUCT TESTS =========================

        [Test, Order(8)]
        public async Task Week7_Day5_CreateProduct_ValidData_Returns_201()
        {
            string token = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(token);
            
            var createBody = new
            {
                Name = $"New Product {Guid.NewGuid()}",
                Description = "A test product",
                Price = 149.99,
                StockQuantity = 50,
                CategoryId = categoryId,
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/product.jpg"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "CreateProduct with valid data should return 201 Created");
        }

        // [Test, Order(9)]
        // public async Task Week7_Day5_CreateProduct_MissingName_Returns_400()
        // {
        //     string token = await GetSellerToken();
        //     long categoryId = await CreateCategoryAsync(token);
            
        //     var createBody = new
        //     {
        //         Description = "Product without name",
        //         Price = 99.99,
        //         StockQuantity = 10,
        //         CategoryId = categoryId
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
        //     request.Headers.Add("Authorization", $"Bearer {token}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateProduct without name should return 400");
        // }

        [Test, Order(10)]
        public async Task Week7_Day5_CreateProduct_NegativePrice_Returns_400()
        {
            string token = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(token);
            
            var createBody = new
            {
                Name = "Invalid Product",
                Description = "Product with negative price",
                Price = -50,
                StockQuantity = 10,
                CategoryId = categoryId
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateProduct with negative price should return 400");
        }

        // ========================= UPDATE PRODUCT TESTS =========================

        // [Test, Order(11)]
        // public async Task Week7_Day5_UpdateProduct_ValidData_Returns_200()
        // {
        //     string token = await GetSellerToken();
        //     long categoryId = await CreateCategoryAsync(token);
            
        //     // Create product first
        //     var createBody = new
        //     {
        //         Name = $"Update Test {Guid.NewGuid()}",
        //         Description = "Original",
        //         Price = 100.00,
        //         StockQuantity = 50,
        //         CategoryId = categoryId,
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/original.jpg"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
        //     createRequest.Headers.Add("Authorization", $"Bearer {token}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdProduct = JsonConvert.DeserializeObject(createResponseString);
        //         long productId = createdProduct.id;

        //         var updateBody = new
        //         {
        //             Id = productId,
        //             Name = $"Updated Product {Guid.NewGuid()}",
        //             Description = "Updated description",
        //             Price = 199.99,
        //             StockQuantity = 75,
        //             CategoryId = categoryId,
        //             ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/updated.jpg"
        //         };

        //         var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/Product/{productId}");
        //         updateRequest.Headers.Add("Authorization", $"Bearer {token}");
        //         updateRequest.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
        //         HttpResponseMessage response = await _httpClient.SendAsync(updateRequest);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "UpdateProduct should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create product for test");
        //     }
        // }

        // [Test, Order(12)]
        // public async Task Week7_Day5_UpdateProduct_InvalidId_Returns_404()
        // {
        //     string token = await GetSellerToken();
        //     long categoryId = await CreateCategoryAsync(token);
            
        //     long nonExistentId = 999999;
        //     var updateBody = new
        //     {
        //         Id = nonExistentId,
        //         Name = "Updated Name",
        //         Description = "Updated",
        //         Price = 99.99,
        //         StockQuantity = 10,
        //         CategoryId = categoryId
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Put, $"/api/Product/{nonExistentId}");
        //     request.Headers.Add("Authorization", $"Bearer {token}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "UpdateProduct with invalid ID should return 404");
        // }

        // ========================= UPDATE STOCK TESTS =========================

        // [Test, Order(13)]
        // public async Task Week7_Day5_UpdateProductStock_ValidData_Returns_200()
        // {
        //     string token = await GetSellerToken();
        //     long categoryId = await CreateCategoryAsync(token);
            
        //     // Create product first
        //     var createBody = new
        //     {
        //         Name = $"Stock Test {Guid.NewGuid()}",
        //         Description = "Stock test",
        //         Price = 50.00,
        //         StockQuantity = 100,
        //         CategoryId = categoryId
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
        //     createRequest.Headers.Add("Authorization", $"Bearer {token}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdProduct = JsonConvert.DeserializeObject(createResponseString);
        //         long productId = createdProduct.id;

        //         int newStockQuantity = 200;

        //         var stockRequest = new HttpRequestMessage(HttpMethod.Patch, $"/api/Product/{productId}/stock");
        //         stockRequest.Headers.Add("Authorization", $"Bearer {token}");
        //         stockRequest.Content = new StringContent(newStockQuantity.ToString(), Encoding.UTF8, "application/json");
        //         HttpResponseMessage response = await _httpClient.SendAsync(stockRequest);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "UpdateProductStock should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create product for test");
        //     }
        // }

        // ========================= ACTIVATE/DEACTIVATE PRODUCT TESTS =========================

        [Test, Order(14)]
        public async Task Week7_Day5_DeactivateProduct_ValidId_Returns_200()
        {
            string token = await GetSellerToken();
            long categoryId = await CreateCategoryAsync(token);
            
            // Create product first
            var createBody = new
            {
                Name = $"Deactivate Test {Guid.NewGuid()}",
                Description = "Deactivation test",
                Price = 50.00,
                StockQuantity = 50,
                CategoryId = categoryId
            };

            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            createRequest.Headers.Add("Authorization", $"Bearer {token}");
            createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            var createResponse = await _httpClient.SendAsync(createRequest);
            
            if (createResponse.StatusCode == HttpStatusCode.Created)
            {
                string createResponseString = await createResponse.Content.ReadAsStringAsync();
                dynamic createdProduct = JsonConvert.DeserializeObject(createResponseString);
                long productId = createdProduct.id;

                var deactivateRequest = new HttpRequestMessage(HttpMethod.Patch, $"/api/Product/{productId}/deactivate");
                deactivateRequest.Headers.Add("Authorization", $"Bearer {token}");
                HttpResponseMessage response = await _httpClient.SendAsync(deactivateRequest);
                
                string responseString = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "DeactivateProduct should return 200 OK");
            }
            else
            {
                Assert.Inconclusive("Could not create product for test");
            }
        }

        // ========================= DELETE PRODUCT TESTS =========================

        [Test, Order(15)]
        public async Task Week7_Day5_DeleteProduct_ValidId_Returns_200()
        {
            string token = await GetAdminToken();
            long categoryId = await CreateCategoryAsync(token);
            
            // Create product first
            var createBody = new
            {
                Name = $"Delete Test {Guid.NewGuid()}",
                Description = "To be deleted",
                Price = 50.00,
                StockQuantity = 50,
                CategoryId = categoryId
            };

            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            createRequest.Headers.Add("Authorization", $"Bearer {token}");
            createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            var createResponse = await _httpClient.SendAsync(createRequest);
            
            if (createResponse.StatusCode == HttpStatusCode.Created)
            {
                string createResponseString = await createResponse.Content.ReadAsStringAsync();
                dynamic createdProduct = JsonConvert.DeserializeObject(createResponseString);
                long productId = createdProduct.id;

                var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/Product/{productId}");
                deleteRequest.Headers.Add("Authorization", $"Bearer {token}");
                HttpResponseMessage response = await _httpClient.SendAsync(deleteRequest);
                
                string responseString = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "DeleteProduct should return 200 OK");
            }
            else
            {
                Assert.Inconclusive("Could not create product for test");
            }
        }

        // [Test, Order(16)]
        // public async Task Week7_Day5_DeleteProduct_InvalidId_Returns_404()
        // {
        //     string token = await GetAdminToken();
            
        //     long nonExistentId = 999999;
        //     var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/Product/{nonExistentId}");
        //     request.Headers.Add("Authorization", $"Bearer {token}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "DeleteProduct with invalid ID should return 404");
        // }
    }
}
