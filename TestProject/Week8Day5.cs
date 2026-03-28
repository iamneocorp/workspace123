// Order and Cart API Endpoint Tests
// using dotnetapp2.Data;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Linq;
using System.Reflection;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Collections.Generic;


namespace dotnetapp.Week8Day5
{
    [TestFixture]
    public class Week8Day5Tests
    {
        // private AppDbContext _context; 
        private HttpClient _httpClient;
        private HttpClient _httpClient1;

        [SetUp]
        public void Setup()
        {
            // var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;
            // _context = new AppDbContext(options);
           
            _httpClient = new HttpClient();
            _httpClient1 = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:8079");
            _httpClient1.BaseAddress = new Uri("http://localhost:8075");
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

        // Helper method to get customer token and userId
        private async Task<(string token, long userId)> GetCustomerTokenAndUserId()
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
            await _httpClient1.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient1.PostAsync("/api/auth/login", 
                new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            return (loginData?.token.ToString(), (long)loginData?.user?.id);
        }

        // Helper method to get admin token
        private async Task<(string token, long userId)> GetAdminTokenAndUserId()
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
            await _httpClient1.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient1.PostAsync("/api/auth/login", 
                new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            return (loginData?.token.ToString(), (long)loginData?.user?.id);
        }

        // Helper method to get seller token
        private async Task<(string token, long userId)> GetSellerTokenAndUserId()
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
            await _httpClient1.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient1.PostAsync("/api/auth/login", 
                new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            return (loginData?.token.ToString(), (long)loginData?.user?.id);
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
            
            var response = await _httpClient1.SendAsync(request);
            
            if (response.StatusCode == HttpStatusCode.Created)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                dynamic createdCategory = JsonConvert.DeserializeObject(responseString);
                return (long)createdCategory.id;
            }
            
            return 1;
        }

        // Helper method to create a product and return its ID
        private async Task<long> CreateProductAsync(string token, long categoryId)
        {
            var productBody = new
            {
                Name = $"Test Product {Guid.NewGuid()}",
                Description = "Test product",
                Price = 99.99,
                StockQuantity = 100,
                CategoryId = categoryId,
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/product.jpg"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(productBody), Encoding.UTF8, "application/json");
            
            var response = await _httpClient1.SendAsync(request);
            
            if (response.StatusCode == HttpStatusCode.Created)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                dynamic createdProduct = JsonConvert.DeserializeObject(responseString);
                return (long)createdProduct.id;
            }
            
            return 1;
        }

        // ========================= CART ENDPOINT TESTS =========================

        [Test]
        public async Task Week8_Day5_GetCart_WithCustomerToken_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/cart/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetCart should return 200 OK");
        }

        [Test]
        public async Task Week8_Day5_AddToCart_ValidData_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            var addToCartBody = new
            {
                userId = userId,
                productId = productId,
                quantity = 2,
                price = 99.99
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/cart/add");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            request.Content = new StringContent(JsonConvert.SerializeObject(addToCartBody), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "AddToCart with valid data should return 200 OK");
        }

        [Test]
        public async Task Week8_Day5_AddToCart_WithoutAuth_Returns_401()
        {
            var addToCartBody = new
            {
                userId = 1,
                productId = 1,
                quantity = 2,
                price = 99.99
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/cart/add", 
                new StringContent(JsonConvert.SerializeObject(addToCartBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "AddToCart without auth should return 401 Unauthorized");
        }

        // [Test]
        // public async Task Week8_Day5_UpdateCartQuantity_ValidData_Returns_200()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);
            
        //     var updateBody = new
        //     {
        //         userId = userId,
        //         productId = productId,
        //         quantity = 3
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Put, "/api/cart/update");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK).Or.EqualTo(HttpStatusCode.BadRequest), 
        //         "UpdateCartQuantity should return 200 OK or 400 if item doesn't exist");
        // }

        // [Test]
        // public async Task Week8_Day5_RemoveFromCart_ValidData_Returns_200()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);

        //     var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/cart/remove?userId={userId}&productId={productId}");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK).Or.EqualTo(HttpStatusCode.BadRequest), 
        //         "RemoveFromCart should return 200 OK or 400 if item doesn't exist");
        // }

        [Test]
        public async Task Week8_Day5_ClearCart_ValidUserId_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/cart/clear/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK).Or.EqualTo(HttpStatusCode.BadRequest), 
                "ClearCart should return 200 OK or 400 if cart doesn't exist");
        }

        // ========================= ORDER ENDPOINT TESTS =========================

        // [Test]
        // public async Task Week8_Day5_CreateOrder_ValidData_Returns_201()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);
            
        //     var orderBody = new
        //     {
        //         userId = userId,
        //         totalAmount = 199.98,
        //         shippingAddress = "123 Main St, City, Country",
        //         items = new List<Dictionary<string, object>>
        //         {
        //             new Dictionary<string, object>
        //             {
        //                 { "productId", productId },
        //                 { "quantity", 2 },
        //                 { "price", 99.99 }
        //             }
        //         }
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/orders");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(orderBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "CreateOrder with valid data should return 201 Created");
        // }

        // [Test]
        // public async Task Week8_Day5_CreateOrder_MissingFields_Returns_400()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
        //     var orderBody = new
        //     {
        //         userId = userId
        //         // Missing totalAmount and items
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/orders");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(orderBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateOrder with missing fields should return 400 Bad Request");
        // }

        [Test]
        public async Task Week8_Day5_CreateOrder_WithoutAuth_Returns_401()
        {
            var orderBody = new
            {
                userId = 1,
                totalAmount = 99.99,
                items = new List<Dictionary<string, object>>()
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/orders", 
                new StringContent(JsonConvert.SerializeObject(orderBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "CreateOrder without auth should return 401 Unauthorized");
        }

        [Test]
        public async Task Week8_Day5_GetOrdersByUserId_WithAuth_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/orders/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetOrdersByUserId should return 200 OK");
        }

        // [Test]
        // public async Task Week8_Day5_GetAllOrders_WithAdminAuth_Returns_200()
        // {
        //     var (adminToken, adminUserId) = await GetAdminTokenAndUserId();
            
        //     var request = new HttpRequestMessage(HttpMethod.Get, "/api/orders");
        //     request.Headers.Add("Authorization", $"Bearer {adminToken}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetAllOrders with admin token should return 200 OK");
        // }

        [Test]
        public async Task Week8_Day5_GetAllOrders_WithCustomerAuth_Returns_403()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/orders");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode, "GetAllOrders with customer token should return 403 Forbidden");
        }

        // [Test]
        // public async Task Week8_Day5_UpdateOrderStatus_WithSellerAuth_Returns_200_Or_400()
        // {
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long orderId = 999999; // Non-existent order
            
        //     var statusBody = new
        //     {
        //         status = "CONFIRMED"
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Put, $"/api/orders/{orderId}/status");
        //     request.Headers.Add("Authorization", $"Bearer {sellerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(statusBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK).Or.EqualTo(HttpStatusCode.BadRequest), 
        //         "UpdateOrderStatus should return 200 OK or 400 if order doesn't exist");
        // }

        [Test]
        public async Task Week8_Day5_GetSellerOrders_WithSellerAuth_Returns_200()
        {
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
            
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/orders/seller/my-orders");
            request.Headers.Add("Authorization", $"Bearer {sellerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetSellerOrders with seller token should return 200 OK");
        }


        
    }
}
