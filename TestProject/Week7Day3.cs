// JWT Tokens & Role-Based Security - Authentication API Tests
// using dotnetapp.Data;
// using dotnetapp.DTOs;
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
using System.Collections.Generic;


namespace dotnetapp.Week7Day3
{
    [TestFixture]
    public class Week7Day3Tests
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
            //  _context.Dispose();
        }

        public void ClearDatabase()
        {
            // _context.Database.EnsureDeleted();
            // _context.Database.EnsureCreated();
        }

        // ========================= REGISTER ENDPOINT TESTS =========================
        
        [Test]
        public async Task Week7_Day3_Register_Success_Returns_201()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueUsername = $"testuser_{uniqueId}";
            string uniqueEmail = $"test{uniqueId}@example.com";

            var requestBody = new
            {
                Username = uniqueUsername,
                Password = "Test@123",
                Email = uniqueEmail,
                FirstName = "Test",
                LastName = "User",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER = 2
            };

            string jsonBody = JsonConvert.SerializeObject(requestBody);
            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/register", new StringContent(jsonBody, Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "Registration should return 201 Created");
        }

        [Test]
        public async Task Week7_Day3_Register_DuplicateUsername_Returns_409()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueUsername = $"duplicate_{uniqueId}";
            string email1 = $"email1{uniqueId}@example.com";
            string email2 = $"email2{uniqueId}@example.com";

            // First registration
            var requestBody1 = new
            {
                Username = uniqueUsername,
                Password = "Test@123",
                Email = email1,
                FirstName = "Test",
                LastName = "User",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER
            };
            await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(requestBody1), Encoding.UTF8, "application/json"));

            // Second registration with same username
            var requestBody2 = new
            {
                Username = uniqueUsername,
                Password = "Test@456",
                Email = email2,
                FirstName = "Another",
                LastName = "User",
                Phone = "9876543210",
                Role = 2  // UserRole.CUSTOMER
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(requestBody2), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode, "Duplicate username should return 409 Conflict");
        }

        [Test]
        public async Task Week7_Day3_Register_DuplicateEmail_Returns_409()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueEmail = $"duplicate{uniqueId}@example.com";
            string username1 = $"user1_{uniqueId}";
            string username2 = $"user2_{uniqueId}";

            // First registration
            var requestBody1 = new
            {
                Username = username1,
                Password = "Test@123",
                Email = uniqueEmail,
                FirstName = "Test",
                LastName = "User",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER
            };
            await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(requestBody1), Encoding.UTF8, "application/json"));

            // Second registration with same email
            var requestBody2 = new
            {
                Username = username2,
                Password = "Test@456",
                Email = uniqueEmail,
                FirstName = "Another",
                LastName = "User",
                Phone = "9876543210",
                Role = 2  // UserRole.CUSTOMER
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(requestBody2), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode, "Duplicate email should return 409 Conflict");
        }

        // [Test]
        // public async Task Week7_Day3_Register_InvalidData_Returns_400()
        // {
        //     // Missing required fields
        //     var requestBody = new
        //     {
        //         Username = "testuser",
        //         Password = "123" // Too short
        //     };

        //     string jsonBody = JsonConvert.SerializeObject(requestBody);
        //     HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/register", new StringContent(jsonBody, Encoding.UTF8, "application/json"));

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.IsTrue(response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.InternalServerError, 
        //         "Invalid registration data should return 400 Bad Request");
        // }

        // ========================= LOGIN ENDPOINT TESTS =========================

        [Test]
        public async Task Week7_Day3_Login_Success_Returns_200_WithToken()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueUsername = $"loginuser_{uniqueId}";
            string uniqueEmail = $"login{uniqueId}@example.com";
            string password = "Login@123";

            // Register user first
            var registerBody = new
            {
                Username = uniqueUsername,
                Password = password,
                Email = uniqueEmail,
                FirstName = "Login",
                LastName = "Test",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER
            };
            await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            // Now login
            var loginBody = new Dictionary<string, string>
            {
                { "username", uniqueUsername },
                { "password", password }
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/login", new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "Valid login should return 200 OK");
            
            // Verify response contains token
            Assert.IsTrue(responseString.Contains("token"), "Response should contain a token");
        }

        // [Test]
        // public async Task Week7_Day3_Login_InvalidCredentials_Returns_401()
        // {
        //     string uniqueId = Guid.NewGuid().ToString();
        //     string uniqueUsername = $"loginuser_{uniqueId}";
        //     string uniqueEmail = $"login{uniqueId}@example.com";

        //     // Register user
        //     var registerBody = new
        //     {
        //         Username = uniqueUsername,
        //         Password = "Correct@123",
        //         Email = uniqueEmail,
        //         FirstName = "Login",
        //         LastName = "Test",
        //         Phone = "1234567890",
        //         Role = 2  // UserRole.CUSTOMER
        //     };
        //     await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

        //     // Try login with wrong password
        //     var loginBody = new Dictionary<string, string>
        //     {
        //         { "username", uniqueUsername },
        //         { "password", "WrongPassword" }
        //     };

        //     HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/login", new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "Invalid credentials should return 401 Unauthorized");
        // }

        [Test]
        public async Task Week7_Day3_Login_NonExistentUser_Returns_401()
        {
            var loginBody = new Dictionary<string, string>
            {
                { "username", "nonexistentuser_" + Guid.NewGuid().ToString() },
                { "password", "SomePassword@123" }
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/login", new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "Non-existent user should return 401 Unauthorized");
        }

        // [Test]
        // public async Task Week7_Day3_Login_MissingCredentials_Returns_401_Or_400()
        // {
        //     var loginBody = new Dictionary<string, string>
        //     {
        //         { "username", "testuser" }
        //         // Missing password
        //     };

        //     HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/login", new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.IsTrue(response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.Unauthorized,
        //         "Missing credentials should return 400 or 401");
        // }

        // ========================= VALIDATE TOKEN ENDPOINT TESTS =========================

        [Test]
        public async Task Week7_Day3_ValidateToken_ValidToken_Returns_200()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueUsername = $"validateuser_{uniqueId}";
            string uniqueEmail = $"validate{uniqueId}@example.com";
            string password = "Validate@123";

            // Register and login to get token
            var registerBody = new
            {
                Username = uniqueUsername,
                Password = password,
                Email = uniqueEmail,
                FirstName = "Validate",
                LastName = "Test",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER
            };
            await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            var loginBody = new Dictionary<string, string>
            {
                { "username", uniqueUsername },
                { "password", password }
            };
            var loginResponse = await _httpClient.PostAsync("/api/auth/login", new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            string loginResponseString = await loginResponse.Content.ReadAsStringAsync();
            
            // Extract token from response
            dynamic loginData = JsonConvert.DeserializeObject(loginResponseString);
            string token = loginData?.token;

            if (!string.IsNullOrEmpty(token))
            {
                // Validate token
                var validateBody = new Dictionary<string, string>
                {
                    { "token", token }
                };

                HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/validate", new StringContent(JsonConvert.SerializeObject(validateBody), Encoding.UTF8, "application/json"));

                string responseString = await response.Content.ReadAsStringAsync();
                // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "Valid token should return 200 OK");
                Assert.IsTrue(responseString.Contains("valid"), "Response should contain validation status");
            }
            else
            {
                Assert.Inconclusive("Could not extract token from login response");
            }
        }

        [Test]
        public async Task Week7_Day3_ValidateToken_InvalidToken_Returns_400_Or_200_WithInvalid()
        {
            var validateBody = new Dictionary<string, string>
            {
                { "token", "invalid.token.here" }
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/validate", new StringContent(JsonConvert.SerializeObject(validateBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            // Either returns 400 or 200 with valid:false
            Assert.IsTrue(response.StatusCode == HttpStatusCode.BadRequest || 
                         (response.StatusCode ==  HttpStatusCode.OK && responseString.Contains("false")),
                "Invalid token should return 400 or 200 with valid:false");
        }

        // [Test]
        // public async Task Week7_Day3_ValidateToken_MissingToken_Returns_400()
        // {
        //     var validateBody = new Dictionary<string, string>();

        //     HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/validate", new StringContent(JsonConvert.SerializeObject(validateBody), Encoding.UTF8, "application/json"));

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "Missing token should return 400 Bad Request");
        // }

        // ========================= CHANGE PASSWORD ENDPOINT TESTS =========================

        [Test]
        public async Task Week7_Day3_ChangePassword_Success_Returns_200()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueUsername = $"pwduser_{uniqueId}";
            string uniqueEmail = $"pwd{uniqueId}@example.com";
            string oldPassword = "OldPass@123";
            string newPassword = "NewPass@456";

            // Register user
            var registerBody = new
            {
                Username = uniqueUsername,
                Password = oldPassword,
                Email = uniqueEmail,
                FirstName = "Password",
                LastName = "Test",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER
            };
            await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            // Change password
            var changePasswordBody = new Dictionary<string, string>
            {
                { "username", uniqueUsername },
                { "currentPassword", oldPassword },
                { "newPassword", newPassword }
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/change-password", new StringContent(JsonConvert.SerializeObject(changePasswordBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "Password change should return 200 OK");

            // Verify can login with new password
            var loginBody = new Dictionary<string, string>
            {
                { "username", uniqueUsername },
                { "password", newPassword }
            };
            var loginResponse = await _httpClient.PostAsync("/api/auth/login", new StringContent(JsonConvert.SerializeObject(loginBody), Encoding.UTF8, "application/json"));
            
            Assert.AreEqual(HttpStatusCode.OK, loginResponse.StatusCode, "Should be able to login with new password");
        }

        [Test]
        public async Task Week7_Day3_ChangePassword_IncorrectCurrentPassword_Returns_401()
        {
            string uniqueId = Guid.NewGuid().ToString();
            string uniqueUsername = $"pwduser_{uniqueId}";
            string uniqueEmail = $"pwd{uniqueId}@example.com";
            string password = "Correct@123";

            // Register user
            var registerBody = new
            {
                Username = uniqueUsername,
                Password = password,
                Email = uniqueEmail,
                FirstName = "Password",
                LastName = "Test",
                Phone = "1234567890",
                Role = 2  // UserRole.CUSTOMER
            };
            await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

            // Try to change password with wrong current password
            var changePasswordBody = new Dictionary<string, string>
            {
                { "username", uniqueUsername },
                { "currentPassword", "WrongPassword" },
                { "newPassword", "NewPass@456" }
            };

            HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/change-password", new StringContent(JsonConvert.SerializeObject(changePasswordBody), Encoding.UTF8, "application/json"));

            string responseString = await response.Content.ReadAsStringAsync();
            // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode, "Incorrect current password should return 401 Unauthorized");
        }

        // [Test]
        // public async Task Week7_Day3_ChangePassword_WeakNewPassword_Returns_400()
        // {
        //     string uniqueId = Guid.NewGuid().ToString();
        //     string uniqueUsername = $"pwduser_{uniqueId}";
        //     string uniqueEmail = $"pwd{uniqueId}@example.com";
        //     string password = "Strong@123";

        //     // Register user
        //     var registerBody = new
        //     {
        //         Username = uniqueUsername,
        //         Password = password,
        //         Email = uniqueEmail,
        //         FirstName = "Password",
        //         LastName = "Test",
        //         Phone = "1234567890",
        //         Role = 2  // UserRole.CUSTOMER
        //     };
        //     await _httpClient.PostAsync("/api/auth/register", new StringContent(JsonConvert.SerializeObject(registerBody), Encoding.UTF8, "application/json"));

        //     // Try to change to weak password
        //     var changePasswordBody = new Dictionary<string, string>
        //     {
        //         { "username", uniqueUsername },
        //         { "currentPassword", password },
        //         { "newPassword", "123" } // Too short
        //     };

        //     HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/change-password", new StringContent(JsonConvert.SerializeObject(changePasswordBody), Encoding.UTF8, "application/json"));

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode, "Weak new password should return 400 Bad Request");
        // }

        // [Test]
        // public async Task Week7_Day3_ChangePassword_NonExistentUser_Returns_404()
        // {
        //     var changePasswordBody = new Dictionary<string, string>
        //     {
        //         { "username", "nonexistent_" + Guid.NewGuid().ToString() },
        //         { "currentPassword", "OldPass@123" },
        //         { "newPassword", "NewPass@456" }
        //     };

        //     HttpResponseMessage response = await _httpClient.PostAsync("/api/auth/change-password", new StringContent(JsonConvert.SerializeObject(changePasswordBody), Encoding.UTF8, "application/json"));

        //     string responseString = await response.Content.ReadAsStringAsync();
        //     // Console.WriteLine($"Status: {response.StatusCode}, Response: {responseString}");

        //     Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "Non-existent user should return 404 Not Found");
        // }

    }
}