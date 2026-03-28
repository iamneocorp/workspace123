// Wishlist API Endpoint Tests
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


namespace dotnetapp.Week9Day2
{
    [TestFixture]
    public class Week9Day2Tests
    {
        // private AppDbContext _context; 
        private HttpClient _httpClient;
        private HttpClient _httpClient1;
        private HttpClient _httpClient2;

        [SetUp]
        public void Setup()
        {
            // var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;
            // _context = new AppDbContext(options);
           
            _httpClient = new HttpClient();
            _httpClient1 = new HttpClient();
            _httpClient2 = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:8077");
            _httpClient1.BaseAddress = new Uri("http://localhost:8078");
            _httpClient2.BaseAddress = new Uri("http://localhost:8075");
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
            await _httpClient2.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient2.PostAsync("/api/auth/login", 
                new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            return (loginData?.token.ToString(), (long)loginData?.user?.id);
        }

        // Helper method to get seller token and userId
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
            await _httpClient2.PostAsync("/api/auth/register", 
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", username },
                { "password", password }
            };
            var loginResponse = await _httpClient2.PostAsync("/api/auth/login", 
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
            
            var response = await _httpClient2.SendAsync(request);
            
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
                Description = "Test product for wishlist",
                Price = 99.99,
                StockQuantity = 100,
                CategoryId = categoryId,
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/product.jpg"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Product");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(productBody), Encoding.UTF8, "application/json");
            
            var response = await _httpClient2.SendAsync(request);
            
            if (response.StatusCode == HttpStatusCode.Created)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                dynamic createdProduct = JsonConvert.DeserializeObject(responseString);
                return (long)createdProduct.id;
            }
            
            return 1;
        }

        // ========================= WISHLIST ENDPOINT TESTS =========================

        [Test]
        public async Task Week9_Day2_AddToWishlist_ValidData_Returns_201()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            var wishlistBody = new
            {
                userId = userId,
                productId = productId
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/wishlist");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            request.Content = new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "AddToWishlist with valid data should return 201 Created");
        }

        [Test]
        public async Task Week9_Day2_AddToWishlist_WithoutAuth_Returns_401()
        {
            var wishlistBody = new
            {
                userId = 1,
                productId = 1
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/users/wishlist", 
                new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "AddToWishlist without auth should return 401 Unauthorized");
        }

        // [Test]
        // public async Task Week9_Day2_AddToWishlist_DuplicateProduct_Returns_400()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);
            
        //     var wishlistBody = new
        //     {
        //         userId = userId,
        //         productId = productId
        //     };

        //     var request1 = new HttpRequestMessage(HttpMethod.Post, "/api/users/wishlist");
        //     request1.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request1.Content = new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json");
        //     await _httpClient.SendAsync(request1);

        //     // Try adding the same product again
        //     var request2 = new HttpRequestMessage(HttpMethod.Post, "/api/users/wishlist");
        //     request2.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request2.Content = new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request2);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "AddToWishlist with duplicate product should return 400 Bad Request");
        // }

        // [Test]
        // public async Task Week9_Day2_GetWishlist_WithAuth_Returns_200()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
        //     var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/wishlist/user/{userId}");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetWishlist should return 200 OK");
        // }

        [Test]
        public async Task Week9_Day2_GetWishlist_WithoutAuth_Returns_401()
        {
            long userId = 1;
            
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/users/wishlist/user/{userId}");
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "GetWishlist without auth should return 401 Unauthorized");
        }

        [Test]
        public async Task Week9_Day2_CheckProductInWishlist_ProductExists_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            // First add product to wishlist
            var wishlistBody = new
            {
                userId = userId,
                productId = productId
            };

            var addRequest = new HttpRequestMessage(HttpMethod.Post, "/api/users/wishlist");
            addRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            addRequest.Content = new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json");
            await _httpClient.SendAsync(addRequest);

            // Now check if product is in wishlist
            var checkRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/users/wishlist/check?userId={userId}&productId={productId}");
            checkRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(checkRequest);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "CheckProductInWishlist should return 200 OK");
            
            dynamic responseData = JsonConvert.DeserializeObject(responseString);
            Assert.IsTrue((bool)responseData.exists, "Product should exist in wishlist");
        }

        [Test]
        public async Task Week9_Day2_CheckProductInWishlist_ProductNotExists_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            var checkRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/users/wishlist/check?userId={userId}&productId={productId}");
            checkRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(checkRequest);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "CheckProductInWishlist should return 200 OK");
            
            dynamic responseData = JsonConvert.DeserializeObject(responseString);
            Assert.IsFalse((bool)responseData.exists, "Product should not exist in wishlist");
        }

        // [Test]
        // public async Task Week9_Day2_RemoveFromWishlist_ValidData_Returns_200()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);
            
        //     // First add product to wishlist
        //     var wishlistBody = new
        //     {
        //         userId = userId,
        //         productId = productId
        //     };

        //     var addRequest = new HttpRequestMessage(HttpMethod.Post, "/api/users/wishlist");
        //     addRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     addRequest.Content = new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json");
        //     await _httpClient.SendAsync(addRequest);

        //     // Now remove it
        //     var removeRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/users/wishlist?userId={userId}&productId={productId}");
        //     removeRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(removeRequest);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "RemoveFromWishlist should return 200 OK");
        // }

        // [Test]
        // public async Task Week9_Day2_RemoveFromWishlist_WithoutAuth_Returns_401()
        // {
        //     long userId = 1;
        //     long productId = 1;
            
        //     HttpResponseMessage response = await _httpClient.DeleteAsync($"/api/users/wishlist?userId={userId}&productId={productId}");

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "RemoveFromWishlist without auth should return 401 Unauthorized");
        // }

        [Test]
        public async Task Week9_Day2_ClearWishlist_ValidUserId_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
            long categoryId = await CreateCategoryAsync(sellerToken);
            long productId = await CreateProductAsync(sellerToken, categoryId);
            
            // First add product to wishlist
            var wishlistBody = new
            {
                userId = userId,
                productId = productId
            };

            var addRequest = new HttpRequestMessage(HttpMethod.Post, "/api/users/wishlist");
            addRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            addRequest.Content = new StringContent(JsonConvert.SerializeObject(wishlistBody), Encoding.UTF8, "application/json");
            await _httpClient.SendAsync(addRequest);

            // Now clear the wishlist
            var clearRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/users/wishlist/user/{userId}");
            clearRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(clearRequest);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "ClearWishlist should return 200 OK");
        }

        [Test]
        public async Task Week9_Day2_ClearWishlist_WithoutAuth_Returns_401()
        {
            long userId = 1;
            
            HttpResponseMessage response = await _httpClient.DeleteAsync($"/api/users/wishlist/user/{userId}");

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "ClearWishlist without auth should return 401 Unauthorized");
        }

        // ========================= CONTROLLER EXISTENCE TESTS =========================

        // [Test]
        // public void Week9_Day2_WishlistController_Exists()
        // {
        //     string assemblyName = "dotnetapp4";
        //     string typeName = "dotnetapp4.Controllers.WishlistController";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type controllerType = assembly.GetType(typeName);
        //     Assert.IsNotNull(controllerType, "The WishlistController was not found in the assembly.");
        // }

        [Test]
        public void Week9_Day2_WishlistController_Methods_Exist()
        {
            string assemblyName = "dotnetapp4";
            string typeName = "dotnetapp4.Controllers.WishlistController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);

            MethodInfo addToWishlistMethod = controllerType.GetMethod("AddToWishlist");
            Assert.IsNotNull(addToWishlistMethod, "The AddToWishlist method was not found in the WishlistController.");

            MethodInfo getWishlistMethod = controllerType.GetMethod("GetWishlist");
            Assert.IsNotNull(getWishlistMethod, "The GetWishlist method was not found in the WishlistController.");

            MethodInfo checkProductInWishlistMethod = controllerType.GetMethod("CheckProductInWishlist");
            Assert.IsNotNull(checkProductInWishlistMethod, "The CheckProductInWishlist method was not found in the WishlistController.");

            MethodInfo removeFromWishlistMethod = controllerType.GetMethod("RemoveFromWishlist");
            Assert.IsNotNull(removeFromWishlistMethod, "The RemoveFromWishlist method was not found in the WishlistController.");

            MethodInfo clearWishlistMethod = controllerType.GetMethod("ClearWishlist");
            Assert.IsNotNull(clearWishlistMethod, "The ClearWishlist method was not found in the WishlistController.");
        }

        // [Test]
        // public void Week9_Day2_WishlistService_Exists()
        // {
        //     string assemblyName = "dotnetapp4";
        //     string typeName = "dotnetapp4.Services.WishlistService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     Assert.IsNotNull(serviceType, "The WishlistService was not found in the assembly.");
        // }
    }
}
