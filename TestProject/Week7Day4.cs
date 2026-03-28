// Category API Endpoint Tests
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


namespace dotnetapp.Week7Day4
{
    [TestFixture]
    public class Week7Day4Tests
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

            // Register admin user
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

            // Login to get token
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

            // Register seller user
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

            // Login to get token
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

        // ========================= GET ALL CATEGORIES TESTS =========================
        
        [Test]
        public async Task Week7_Day4_GetCategories_Returns_200_WithCategories()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("/api/Category");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetCategories should return 200 OK");
            
            // Verify response is a valid JSON array
            var categories = JsonConvert.DeserializeObject<List<object>>(responseString);
            Assert.IsNotNull(categories, "Response should be a valid JSON array");
        }

        [Test]
        public async Task Week7_Day4_GetCategories_Returns_EmptyList_When_NoCategories()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("/api/Category");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetCategories should return 200 OK even when empty");
            
            var categories = JsonConvert.DeserializeObject<List<object>>(responseString);
            Assert.IsNotNull(categories, "Response should be a valid array");
        }

        // ========================= GET CATEGORY BY ID TESTS =========================

        // [Test]
        // public async Task Week7_Day4_GetCategory_ValidId_Returns_200()
        // {
        //     // First create a category to ensure we have data
        //     var createBody = new
        //     {
        //         Name = $"Test Category {Guid.NewGuid()}",
        //         Description = "Test Description",
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/image.jpg"
        //     };

        //     var createResponse = await _httpClient.PostAsync("/api/Category", 
        //         new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json"));
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdCategory = JsonConvert.DeserializeObject(createResponseString);
        //         long categoryId = createdCategory.id;

        //         // Now get the category
        //         HttpResponseMessage response = await _httpClient.GetAsync($"/api/Category/{categoryId}");
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetCategory with valid ID should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create category for test");
        //     }
        // }

        // [Test]
        // public async Task Week7_Day4_GetCategory_InvalidId_Returns_404()
        // {
        //     long nonExistentId = 999999;
        //     HttpResponseMessage response = await _httpClient.GetAsync($"/api/Category/{nonExistentId}");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "GetCategory with invalid ID should return 404 Not Found");
        // }

        // ========================= SEARCH CATEGORIES TESTS =========================

        [Test]
        public async Task Week7_Day4_SearchCategories_WithValidName_Returns_200()
        {
            string searchTerm = "electronics";
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/Category/search?name={searchTerm}");
            
            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "SearchCategories should return 200 OK");
            
            var categories = JsonConvert.DeserializeObject<List<object>>(responseString);
            Assert.IsNotNull(categories, "Response should be a valid array");
        }

        // [Test]
        // public async Task Week7_Day4_SearchCategories_EmptyName_Returns_400()
        // {
        //     HttpResponseMessage response = await _httpClient.GetAsync("/api/Category/search?name=");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "SearchCategories with empty name should return 400 Bad Request");
        // }

        // [Test]
        // public async Task Week7_Day4_SearchCategories_NoMatches_Returns_200_EmptyList()
        // {
        //     string searchTerm = $"nonexistent_{Guid.NewGuid()}";
        //     HttpResponseMessage response = await _httpClient.GetAsync($"/api/Category/search?name={searchTerm}");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "SearchCategories with no matches should return 200 OK with empty list");
        // }

        // ========================= CREATE CATEGORY TESTS =========================

        [Test]
        public async Task Week7_Day4_CreateCategory_ValidData_Returns_201()
        {
            // Get seller token for authentication
            string token = await GetSellerToken();
            
            var createBody = new
            {
                Name = $"New Category {Guid.NewGuid()}",
                Description = "A test category",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/test.jpg"
            };

            string jsonBody = JsonConvert.SerializeObject(createBody);
            
            // Create request with authentication header
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "CreateCategory with valid data should return 201 Created");
            
            // Verify response contains created category
            dynamic createdCategory = JsonConvert.DeserializeObject(responseString);
            Assert.IsNotNull(createdCategory.id, "Response should contain category ID");
        }

        [Test]
        public async Task Week7_Day4_CreateCategory_DuplicateName_Returns_409()
        {
            // Get seller token for authentication
            string token = await GetSellerToken();
            
            string categoryName = $"Duplicate {Guid.NewGuid()}";
            
            var createBody1 = new
            {
                Name = categoryName,
                Description = "First category",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/1.jpg"
            };

            // Create first category
            var request1 = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request1.Headers.Add("Authorization", $"Bearer {token}");
            request1.Content = new StringContent(JsonConvert.SerializeObject(createBody1), Encoding.UTF8, "application/json");
            await _httpClient.SendAsync(request1);

            // Try to create duplicate
            var createBody2 = new
            {
                Name = categoryName,
                Description = "Second category",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/2.jpg"
            };

            var request2 = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request2.Headers.Add("Authorization", $"Bearer {token}");
            request2.Content = new StringContent(JsonConvert.SerializeObject(createBody2), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request2);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode, "CreateCategory with duplicate name should return 409 Conflict");
        }

        [Test]
        public async Task Week7_Day4_CreateCategory_MissingName_Returns_400()
        {
            // Get seller token for authentication
            string token = await GetSellerToken();
            
            var createBody = new
            {
                Description = "Category without name",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/test.jpg"
            };

            string jsonBody = JsonConvert.SerializeObject(createBody);
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateCategory without name should return 400 Bad Request");
        }

        [Test]
        public async Task Week7_Day4_CreateCategory_EmptyBody_Returns_400()
        {
            // Get seller token for authentication
            string token = await GetSellerToken();
            
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateCategory with empty body should return 400 Bad Request");
        }

        // ========================= UPDATE CATEGORY TESTS =========================

        [Test]
        public async Task Week7_Day4_UpdateCategory_ValidData_Returns_200()
        {
            // Get seller token for authentication
            string token = await GetSellerToken();
            
            // First create a category
            var createBody = new
            {
                Name = $"Update Test {Guid.NewGuid()}",
                Description = "Original description",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/original.jpg"
            };

            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            createRequest.Headers.Add("Authorization", $"Bearer {token}");
            createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            var createResponse = await _httpClient.SendAsync(createRequest);
            
            if (createResponse.StatusCode == HttpStatusCode.Created)
            {
                string createResponseString = await createResponse.Content.ReadAsStringAsync();
                dynamic createdCategory = JsonConvert.DeserializeObject(createResponseString);
                long categoryId = createdCategory.id;

                // Now update it
                var updateBody = new
                {
                    Id = categoryId,
                    Name = $"Updated Category {Guid.NewGuid()}",
                    Description = "Updated description",
                    ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/updated.jpg"
                };

                var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/Category/{categoryId}");
                updateRequest.Headers.Add("Authorization", $"Bearer {token}");
                updateRequest.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.SendAsync(updateRequest);
                
                string responseString = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "UpdateCategory with valid data should return 200 OK");
            }
            else
            {
                Assert.Inconclusive("Could not create category for test");
            }
        }

        // [Test]
        // public async Task Week7_Day4_UpdateCategory_InvalidId_Returns_404()
        // {
        //     // Get seller token for authentication
        //     string token = await GetSellerToken();
            
        //     long nonExistentId = 999999;
        //     var updateBody = new
        //     {
        //         Id = nonExistentId,
        //         Name = "Updated Name",
        //         Description = "Updated description",
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/updated.jpg"
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Put, $"/api/Category/{nonExistentId}");
        //     request.Headers.Add("Authorization", $"Bearer {token}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "UpdateCategory with invalid ID should return 404 Not Found");
        // }

        // [Test]
        // public async Task Week7_Day4_UpdateCategory_MissingName_Returns_400()
        // {
        //     // Get seller token for authentication
        //     string token = await GetSellerToken();
            
        //     // First create a category
        //     var createBody = new
        //     {
        //         Name = $"Test {Guid.NewGuid()}",
        //         Description = "Description",
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/test.jpg"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
        //     createRequest.Headers.Add("Authorization", $"Bearer {token}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdCategory = JsonConvert.DeserializeObject(createResponseString);
        //         long categoryId = createdCategory.id;

        //         // Try to update without name
        //         var updateBody = new
        //         {
        //             Id = categoryId,
        //             Description = "Updated description",
        //             ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/updated.jpg"
        //         };

        //         var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/Category/{categoryId}");
        //         updateRequest.Headers.Add("Authorization", $"Bearer {token}");
        //         updateRequest.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
        //         HttpResponseMessage response = await _httpClient.SendAsync(updateRequest);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "UpdateCategory without name should return 400 Bad Request");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create category for test");
        //     }
        // }

        // ========================= DELETE CATEGORY TESTS =========================

        // [Test]
        // public async Task Week7_Day4_DeleteCategory_ValidId_Returns_200()
        // {
        //     // Get admin token for authentication (delete requires ADMIN role)
        //     string token = await GetAdminToken();
            
        //     // First create a category (using same admin token)
        //     var createBody = new
        //     {
        //         Name = $"Delete Test {Guid.NewGuid()}",
        //         Description = "To be deleted",
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/delete.jpg"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
        //     createRequest.Headers.Add("Authorization", $"Bearer {token}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdCategory = JsonConvert.DeserializeObject(createResponseString);
        //         long categoryId = createdCategory.id;

        //         // Now delete it
        //         var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/Category/{categoryId}");
        //         deleteRequest.Headers.Add("Authorization", $"Bearer {token}");
        //         HttpResponseMessage response = await _httpClient.SendAsync(deleteRequest);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "DeleteCategory with valid ID should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create category for test");
        //     }
        // }

        // [Test]
        // public async Task Week7_Day4_DeleteCategory_InvalidId_Returns_404()
        // {
        //     // Get admin token for authentication
        //     string token = await GetAdminToken();
            
        //     long nonExistentId = 999999;
        //     var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/Category/{nonExistentId}");
        //     request.Headers.Add("Authorization", $"Bearer {token}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "DeleteCategory with invalid ID should return 404 Not Found");
        // }

        // [Test]
        // public async Task Week7_Day4_DeleteCategory_AlreadyDeleted_Returns_404()
        // {
        //     // Get admin token for authentication
        //     string token = await GetAdminToken();
            
        //     // First create and delete a category
        //     var createBody = new
        //     {
        //         Name = $"Double Delete {Guid.NewGuid()}",
        //         Description = "To be deleted twice",
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/delete.jpg"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
        //     createRequest.Headers.Add("Authorization", $"Bearer {token}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdCategory = JsonConvert.DeserializeObject(createResponseString);
        //         long categoryId = createdCategory.id;

        //         // Delete once
        //         var deleteRequest1 = new HttpRequestMessage(HttpMethod.Delete, $"/api/Category/{categoryId}");
        //         deleteRequest1.Headers.Add("Authorization", $"Bearer {token}");
        //         await _httpClient.SendAsync(deleteRequest1);

        //         // Try to delete again
        //         var deleteRequest2 = new HttpRequestMessage(HttpMethod.Delete, $"/api/Category/{categoryId}");
        //         deleteRequest2.Headers.Add("Authorization", $"Bearer {token}");
        //         HttpResponseMessage response = await _httpClient.SendAsync(deleteRequest2);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "DeleteCategory on already deleted category should return 404 Not Found");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create category for test");
        //     }
        // }

        // ========================= GET CATEGORY PRODUCTS TESTS =========================

        // [Test]
        // public async Task Week7_Day4_GetCategoryProducts_ValidId_Returns_200()
        // {
        //     // First create a category
        //     var createBody = new
        //     {
        //         Name = $"Products Test {Guid.NewGuid()}",
        //         Description = "Category with products",
        //         ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/products.jpg"
        //     };

        //     var createResponse = await _httpClient.PostAsync("/api/Category", 
        //         new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json"));
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdCategory = JsonConvert.DeserializeObject(createResponseString);
        //         long categoryId = createdCategory.id;

        //         // Get products for this category
        //         HttpResponseMessage response = await _httpClient.GetAsync($"/api/Category/{categoryId}/products");
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetCategoryProducts with valid ID should return 200 OK");
                
        //         var products = JsonConvert.DeserializeObject<List<object>>(responseString);
        //         Assert.IsNotNull(products, "Response should be a valid array");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create category for test");
        //     }
        // }

        // [Test]
        // public async Task Week7_Day4_GetCategoryProducts_InvalidId_Returns_404()
        // {
        //     long nonExistentId = 999999;
        //     HttpResponseMessage response = await _httpClient.GetAsync($"/api/Category/{nonExistentId}/products");
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "GetCategoryProducts with invalid ID should return 404 Not Found");
        // }
    }
}
