// API Gateway (Ocelot) Endpoint Tests - Testing routing through localhost:8080
// using dotnetapp.Data;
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


namespace dotnetapp.Week9Day3
{
    [TestFixture]
    public class Week9Day3Tests
    {
        // private AppDbContext _context; 
        private HttpClient _httpClient;

        [SetUp]
        public void Setup()
        {
            // var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;
            // _context = new AppDbContext(options);
           
            // API Gateway runs on port 8080
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:8080");
        }

        [TearDown]
        public void TearDown()
        {
            // _context.Dispose();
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
            return (loginData?.token.ToString(), (long)loginData?.user?.id);
        }

        // ========================= GATEWAY ROUTING TESTS =========================

        [Test]
        public async Task Week9_Day3_Gateway_Auth_Register_Routes_To_Port_8075()
        {
            string uniqueId = Guid.NewGuid().ToString();
            
            var registerBody = new
            {
                Username = $"testuser_{uniqueId}",
                Password = "Test@123",
                Email = $"test{uniqueId}@example.com",
                FirstName = "Test",
                LastName = "User",
                Phone = "1234567890",
                Role = 2
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/register",
                new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created).Or.EqualTo(HttpStatusCode.OK),
                "Gateway should route auth/register to port 8075 and return success");
        }

        // [Test]
        // public async Task Week9_Day3_Gateway_Auth_Login_Routes_To_Port_8075()
        // {
        //     var (token, userId) = await GetCustomerTokenAndUserId();

        //     Assert.IsNotNull(token, "Gateway should route auth/login to port 8075 and return token");
        //     Assert.IsTrue(userId > 0, "User ID should be valid");
        // }

        // [Test]
        // public async Task Week9_Day3_Gateway_Category_GetAll_Routes_To_Port_8075()
        // {
        //     HttpResponseMessage response = await _httpClient.GetAsync("/api/Category");

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
        //         "Gateway should route Category GET to port 8075");
        // }

        [Test]
        public async Task Week9_Day3_Gateway_Category_Create_Routes_To_Port_8075()
        {
            var (sellerToken, sellerId) = await GetSellerTokenAndUserId();

            var categoryBody = new
            {
                Name = $"Gateway Test Category {Guid.NewGuid()}",
                Description = "Testing gateway routing",
                ImageUrl = "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/category.jpg"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Category");
            request.Headers.Add("Authorization", $"Bearer {sellerToken}");
            request.Content = new StringContent(JsonConvert.SerializeObject(categoryBody), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode,
                "Gateway should route Category POST to port 8075");
        }

        // [Test]
        // public async Task Week9_Day3_Gateway_Product_GetAll_Routes_To_Port_8075()
        // {
        //     HttpResponseMessage response = await _httpClient.GetAsync("/api/Product");

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
        //         "Gateway should route Product GET to port 8075");
        // }

        // [Test]
        // public async Task Week9_Day3_Gateway_Product_Search_Routes_To_Port_8075()
        // {
        //     HttpResponseMessage response = await _httpClient.GetAsync("/api/Product/search?name=laptop");

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
        //         "Gateway should route Product search to port 8075");
        // }

        // [Test]
        // public async Task Week9_Day3_Gateway_Review_GetAll_Routes_To_Port_8075()
        // {
        //     HttpResponseMessage response = await _httpClient.GetAsync("/api/Review");

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
        //         "Gateway should route Review GET to port 8075");
        // }

        [Test]
        public async Task Week9_Day3_Gateway_Cart_GetByUser_Routes_To_Port_8079()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/cart/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
                "Gateway should route Cart GET to port 8079");
        }

        [Test]
        public async Task Week9_Day3_Gateway_Order_GetByUser_Routes_To_Port_8079()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/orders/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
                "Gateway should route Orders GET to port 8079");
        }

        [Test]
        public async Task Week9_Day3_Gateway_Address_Create_Routes_To_Port_8078()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var addressBody = new
            {
                UserId = userId,
                StreetAddress = "123 Gateway Test Street",
                City = "Test City",
                State = "TS",
                PostalCode = "12345",
                Country = "Test Country",
                IsDefault = true,
                AddressType = 0
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/addresses");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            request.Content = new StringContent(JsonConvert.SerializeObject(addressBody), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode,
                "Gateway should route Address POST to port 8078");
        }

        [Test]
        public async Task Week9_Day3_Gateway_Address_GetByUser_Routes_To_Port_8078()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/addresses/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
                "Gateway should route Address GET to port 8078");
        }

        [Test]
        public async Task Week9_Day3_Gateway_Payment_GetByUser_Routes_To_Port_8078()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/payments/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
                "Gateway should route Payment GET to port 8078");
        }

        [Test]
        public async Task Week9_Day3_Gateway_Wishlist_GetByUser_Routes_To_Port_8077()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();

            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/wishlist/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
                "Gateway should route Wishlist GET to port 8077");
        }

        // [Test]
        // public async Task Week9_Day3_Gateway_Wishlist_Check_Routes_To_Port_8077()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();

        //     var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/wishlist/check?userId={userId}&productId=1");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode,
        //         "Gateway should route Wishlist check to port 8077");
        // }

    }
}
