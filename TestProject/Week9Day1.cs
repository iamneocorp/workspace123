// Address and Payment API Endpoint Tests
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


namespace dotnetapp.Week9Day1
{
    [TestFixture]
    public class Week9Day1Tests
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
            _httpClient1.BaseAddress = new Uri("http://localhost:8075");
            _httpClient.BaseAddress = new Uri("http://localhost:8078");
            _httpClient2.BaseAddress = new Uri("http://localhost:8079");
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

        // Helper method to get admin token and userId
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

        // Helper method to create an order and return its ID
        private async Task<long> CreateOrderAsync(string token, long userId, long productId)
        {
            var orderBody = new
            {
                userId = userId,
                totalAmount = 99.99,
                shippingAddress = "123 Main St, City, Country",
                items = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "productId", productId },
                        { "quantity", 1 },
                        { "price", 99.99 }
                    }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/orders");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(orderBody), Encoding.UTF8, "application/json");
            
            var response = await _httpClient2.SendAsync(request);
            
            if (response.StatusCode == HttpStatusCode.Created)
            {
                string responseString = await response.Content.ReadAsStringAsync();
                dynamic createdOrder = JsonConvert.DeserializeObject(responseString);
                return (long)createdOrder.id;
            }
            
            return 1;
        }

        // ========================= ADDRESS ENDPOINT TESTS =========================

        [Test]
        public async Task Week9_Day1_CreateAddress_ValidData_Returns_201()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            var addressBody = new
            {
                UserId = userId,
                StreetAddress = "123 Main Street",
                City = "New York",
                State = "NY",
                PostalCode = "10001",
                Country = "USA",
                IsDefault = true,
                AddressType = 0  // SHIPPING
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/addresses");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            request.Content = new StringContent(JsonConvert.SerializeObject(addressBody), Encoding.UTF8, "application/json");
            
            HttpResponseMessage response = await _httpClient.SendAsync(request);

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "CreateAddress with valid data should return 201 Created");
        }

        // [Test]
        // public async Task Week9_Day1_CreateAddress_MissingStreetAddress_Returns_400()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
        //     var addressBody = new
        //     {
        //         UserId = userId,
        //         City = "New York",
        //         State = "NY",
        //         PostalCode = "10001",
        //         Country = "USA"
        //         // Missing StreetAddress (required field)
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/addresses");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(addressBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "CreateAddress without StreetAddress should return 400 Bad Request");
        // }

        [Test]
        public async Task Week9_Day1_CreateAddress_WithoutAuth_Returns_401()
        {
            var addressBody = new
            {
                UserId = 1,
                StreetAddress = "123 Main Street",
                City = "New York"
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/users/addresses", 
                new StringContent(JsonConvert.SerializeObject(addressBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "CreateAddress without auth should return 401 Unauthorized");
        }

        [Test]
        public async Task Week9_Day1_GetAddressesByUserId_WithAuth_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/addresses/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetAddressesByUserId should return 200 OK");
        }

       
        // [Test]
        // public async Task Week9_Day1_UpdateAddress_ValidData_Returns_200()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
        //     // First create an address
        //     var createBody = new
        //     {
        //         UserId = userId,
        //         StreetAddress = "123 Old Street",
        //         City = "Old City",
        //         State = "NY",
        //         PostalCode = "10001",
        //         Country = "USA"
        //     };

        //     var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/users/addresses");
        //     createRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
        //     var createResponse = await _httpClient.SendAsync(createRequest);
            
        //     if (createResponse.StatusCode == HttpStatusCode.Created)
        //     {
        //         string createResponseString = await createResponse.Content.ReadAsStringAsync();
        //         dynamic createdAddress = JsonConvert.DeserializeObject(createResponseString);
        //         long addressId = createdAddress.id;

        //         // Now update it
        //         var updateBody = new
        //         {
        //             UserId = userId,
        //             StreetAddress = "456 New Street",
        //             City = "New City",
        //             State = "CA",
        //             PostalCode = "90001",
        //             Country = "USA"
        //         };

        //         var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/users/addresses/{addressId}");
        //         updateRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
        //         updateRequest.Content = new StringContent(JsonConvert.SerializeObject(updateBody), Encoding.UTF8, "application/json");
        //         HttpResponseMessage response = await _httpClient.SendAsync(updateRequest);
                
        //         string responseString = await response.Content.ReadAsStringAsync();
        //         Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "UpdateAddress should return 200 OK");
        //     }
        //     else
        //     {
        //         Assert.Inconclusive("Could not create address for test");
        //     }
        // }

        [Test]
        public async Task Week9_Day1_DeleteAddress_ValidId_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            // First create an address
            var createBody = new
            {
                UserId = userId,
                StreetAddress = "123 Delete Street",
                City = "Delete City",
                State = "NY",
                PostalCode = "10001",
                Country = "USA"
            };

            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/users/addresses");
            createRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
            createRequest.Content = new StringContent(JsonConvert.SerializeObject(createBody), Encoding.UTF8, "application/json");
            var createResponse = await _httpClient.SendAsync(createRequest);
            
            if (createResponse.StatusCode == HttpStatusCode.Created)
            {
                string createResponseString = await createResponse.Content.ReadAsStringAsync();
                dynamic createdAddress = JsonConvert.DeserializeObject(createResponseString);
                long addressId = createdAddress.id;

                // Now delete it
                var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/users/addresses/{addressId}");
                deleteRequest.Headers.Add("Authorization", $"Bearer {customerToken}");
                HttpResponseMessage response = await _httpClient.SendAsync(deleteRequest);
                
                string responseString = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "DeleteAddress should return 200 OK");
            }
            else
            {
                Assert.Inconclusive("Could not create address for test");
            }
        }

        // ========================= PAYMENT ENDPOINT TESTS =========================

        // [Test]
        // public async Task Week9_Day1_ProcessPayment_ValidData_Returns_201()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     var (sellerToken, sellerId) = await GetSellerTokenAndUserId();
        //     long categoryId = await CreateCategoryAsync(sellerToken);
        //     long productId = await CreateProductAsync(sellerToken, categoryId);
        //     long orderId = await CreateOrderAsync(customerToken, userId, productId);
            
        //     var paymentBody = new
        //     {
        //         OrderId = orderId,
        //         UserId = userId,
        //         Amount = 99.99,
        //         PaymentMethod = 0,  // CREDIT_CARD
        //         Status = 0  // PENDING
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/payments");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(paymentBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "ProcessPayment with valid data should return 201 Created");
        // }

        // [Test]
        // public async Task Week9_Day1_ProcessPayment_MissingFields_Returns_400()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
        //     var paymentBody = new
        //     {
        //         UserId = userId,
        //         Amount = 0  // Invalid amount
        //         // Missing OrderId
        //     };

        //     var request = new HttpRequestMessage(HttpMethod.Post, "/api/payments");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     request.Content = new StringContent(JsonConvert.SerializeObject(paymentBody), Encoding.UTF8, "application/json");
            
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "ProcessPayment with missing fields should return 400 Bad Request");
        // }

        [Test]
        public async Task Week9_Day1_ProcessPayment_WithoutAuth_Returns_401()
        {
            var paymentBody = new
            {
                OrderId = 1,
                UserId = 1,
                Amount = 99.99
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/payments", 
                new StringContent(JsonConvert.SerializeObject(paymentBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "ProcessPayment without auth should return 401 Unauthorized");
        }

        [Test]
        public async Task Week9_Day1_GetPaymentsByUserId_WithAuth_Returns_200()
        {
            var (customerToken, userId) = await GetCustomerTokenAndUserId();
            
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/payments/user/{userId}");
            request.Headers.Add("Authorization", $"Bearer {customerToken}");
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            
            string responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetPaymentsByUserId should return 200 OK");
        }

        // [Test]
        // public async Task Week9_Day1_GetPaymentsByOrderId_WithAuth_Returns_200()
        // {
        //     var (customerToken, userId) = await GetCustomerTokenAndUserId();
        //     long orderId = 999999; // Non-existent order
            
        //     var request = new HttpRequestMessage(HttpMethod.Get, $"/api/payments/order/{orderId}");
        //     request.Headers.Add("Authorization", $"Bearer {customerToken}");
        //     HttpResponseMessage response = await _httpClient.SendAsync(request);
            
        //     string responseString = await response.Content.ReadAsStringAsync();
        //     Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "GetPaymentsByOrderId should return 200 OK");
        // }



        // ========================= CONTROLLER EXISTENCE TESTS =========================

        // [Test]
        // public void Week9_Day1_AddressController_Exists()
        // {
        //     string assemblyName = "dotnetapp3";
        //     string typeName = "dotnetapp3.Controllers.AddressController";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type controllerType = assembly.GetType(typeName);
        //     Assert.IsNotNull(controllerType, "The AddressController was not found in the assembly.");
        // }

        // [Test]
        // public void Week9_Day1_PaymentController_Exists()
        // {
        //     string assemblyName = "dotnetapp3";
        //     string typeName = "dotnetapp3.Controllers.PaymentController";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type controllerType = assembly.GetType(typeName);
        //     Assert.IsNotNull(controllerType, "The PaymentController was not found in the assembly.");
        // }

        [Test]
        public void Week9_Day1_AddressController_Methods_Exist()
        {
            string assemblyName = "dotnetapp3";
            string typeName = "dotnetapp3.Controllers.AddressController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);

            MethodInfo createAddressMethod = controllerType.GetMethod("CreateAddress");
            Assert.IsNotNull(createAddressMethod, "The CreateAddress method was not found in the AddressController.");

            MethodInfo getAddressesByUserIdMethod = controllerType.GetMethod("GetAddressesByUserId");
            Assert.IsNotNull(getAddressesByUserIdMethod, "The GetAddressesByUserId method was not found in the AddressController.");

            MethodInfo getAddressByIdMethod = controllerType.GetMethod("GetAddressById");
            Assert.IsNotNull(getAddressByIdMethod, "The GetAddressById method was not found in the AddressController.");

            MethodInfo updateAddressMethod = controllerType.GetMethod("UpdateAddress");
            Assert.IsNotNull(updateAddressMethod, "The UpdateAddress method was not found in the AddressController.");

            MethodInfo deleteAddressMethod = controllerType.GetMethod("DeleteAddress");
            Assert.IsNotNull(deleteAddressMethod, "The DeleteAddress method was not found in the AddressController.");
        }

        [Test]
        public void Week9_Day1_PaymentController_Methods_Exist()
        {
            string assemblyName = "dotnetapp3";
            string typeName = "dotnetapp3.Controllers.PaymentController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);

            MethodInfo processPaymentMethod = controllerType.GetMethod("ProcessPayment");
            Assert.IsNotNull(processPaymentMethod, "The ProcessPayment method was not found in the PaymentController.");

            MethodInfo getPaymentsByUserIdMethod = controllerType.GetMethod("GetPaymentsByUserId");
            Assert.IsNotNull(getPaymentsByUserIdMethod, "The GetPaymentsByUserId method was not found in the PaymentController.");

            MethodInfo getPaymentsByOrderIdMethod = controllerType.GetMethod("GetPaymentsByOrderId");
            Assert.IsNotNull(getPaymentsByOrderIdMethod, "The GetPaymentsByOrderId method was not found in the PaymentController.");

            MethodInfo getPaymentByIdMethod = controllerType.GetMethod("GetPaymentById");
            Assert.IsNotNull(getPaymentByIdMethod, "The GetPaymentById method was not found in the PaymentController.");
        }
    }
}
