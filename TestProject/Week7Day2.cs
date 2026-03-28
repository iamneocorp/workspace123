// Authentication & Authorization API Check with methods
using CommonLibrary.Models;
using dotnetapp.Data;
// using dotnetapp.DTOs;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Linq;
using System.Reflection;
// using dotnetapp.Services;
// using dotnetapp.Repositories;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;


namespace dotnetapp.Week7Day2
{
    [TestFixture]
    public class Week7Day2Tests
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

        // [Test]
        // public void Week7_Day2_User_Properties_Id_ReturnExpectedDataTypes_long()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.User";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type UserType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = UserType.GetProperty("Id");
        //     Assert.IsNotNull(propertyInfo, "The property 'Id' was not found on the User class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(long), propertyType, "The data type of 'Id' property is not as expected (long).");
        // }

        [Test]
        public void Week7_Day2_User_Properties_Username_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.User";
            Assembly assembly = Assembly.Load(assemblyName);
            Type UserType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = UserType.GetProperty("UserName");
            Assert.IsNotNull(propertyInfo, "The property 'UserName' was not found on the User class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'UserName' property is not as expected (string).");
        }

        [Test]
        public void Week7_Day2_User_Properties_Password_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.User";
            Assembly assembly = Assembly.Load(assemblyName);
            Type UserType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = UserType.GetProperty("Password");
            Assert.IsNotNull(propertyInfo, "The property 'Password' was not found on the User class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'Password' property is not as expected (string).");
        }

        [Test]
        public void Week7_Day2_User_Properties_Email_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.User";
            Assembly assembly = Assembly.Load(assemblyName);
            Type UserType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = UserType.GetProperty("Email");
            Assert.IsNotNull(propertyInfo, "The property 'Email' was not found on the User class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'Email' property is not as expected (string).");
        }

        // [Test]
        // public void Week7_Day2_User_Properties_CreatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.User";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type UserType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = UserType.GetProperty("CreatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'CreatedAt' was not found on the User class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(DateTime), propertyType, "The data type of 'CreatedAt' property is not as expected (DateTime).");
        // }

        // IsActive property test
        [Test]
        public void Week7_Day2_User_Properties_IsActive_ReturnExpectedDataTypes_Boolean()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.User";
            Assembly assembly = Assembly.Load(assemblyName);
            Type UserType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = UserType.GetProperty("IsActive");
            Assert.IsNotNull(propertyInfo, "The property 'IsActive' was not found on the User class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(bool), propertyType, "The data type of 'IsActive' property is not as expected (bool).");
        }

        // Role property test
        // [Test]
        // public void Week7_Day2_User_Properties_Role_ReturnExpectedDataTypes_Enum()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.User";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type UserType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = UserType.GetProperty("Role");
        //     Assert.IsNotNull(propertyInfo, "The property 'Role' was not found on the User class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(UserRole), propertyType, "The data type of 'Role' property is not as expected (UserRole enum).");
        // }

        // UserController exists test
        [Test]
        public void Week7_Day2_UserController_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Controllers.UserController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);
            Assert.IsNotNull(controllerType, "The UserController was not found in the assembly.");
        }   

        // User Services exists test
        [Test]
        public void Week7_Day2_UserService_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Services.UserService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            Assert.IsNotNull(serviceType, "The UserService was not found in the assembly.");
        }

        //  in auth controller exist
        [Test]
        public void Week7_Day2_AuthController_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Controllers.AuthController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);
            Assert.IsNotNull(controllerType, "The AuthController was not found in the assembly.");
        }

        //  Auth controler - check for Login methods existence
        [Test]
        public void Week7_Day2_AuthController_Login_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Controllers.AuthController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);
            MethodInfo loginMethod = controllerType.GetMethod("Login");
            Assert.IsNotNull(loginMethod, "The Login method was not found in the AuthController.");
        }

        //  Auth controler - check for Register methods existence
        [Test]
        public void Week7_Day2_AuthController_Register_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Controllers.AuthController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);
            MethodInfo registerMethod = controllerType.GetMethod("Register");
            Assert.IsNotNull(registerMethod, "The Register method was not found in the AuthController.");
        }
        [Test]
        public void Week7_Day2_AuthController_ValidateToken_Method_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Controllers.AuthController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);
            MethodInfo validateMethod = controllerType.GetMethod("ValidateToken");
            Assert.IsNotNull(validateMethod, "The ValidateToken method was not found in the AuthController.");
        }

        [Test]
        public void Week7_Day2_AuthController_ChangePassword_Method_Exists()
        {
            string assemblyName = "dotnetapp";
            string typeName = "dotnetapp.Controllers.AuthController";
            Assembly assembly = Assembly.Load(assemblyName);
            Type controllerType = assembly.GetType(typeName);
            MethodInfo changePasswordMethod = controllerType.GetMethod("ChangePassword");
            Assert.IsNotNull(changePasswordMethod, "The ChangePassword method was not found in the AuthController.");
        }

        // User services - check for GetAllUsers, GetUserById, UpdateUserProfile method esists
        [Test]
        public void Week7_Day2_UserService_Methods_Exists()
        {
            string assemblyName = "dotnetapp";
            string serviceName = "dotnetapp.Services.UserService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(serviceName);
            MethodInfo getAllUsersMethod = serviceType.GetMethod("GetAllUsers");
            Assert.IsNotNull(getAllUsersMethod, "The GetAllUsers method was not found in the UserService.");
            MethodInfo getUserByIdMethod = serviceType.GetMethod("GetUserById");
            Assert.IsNotNull(getUserByIdMethod, "The GetUserById method was not found in the UserService.");
            MethodInfo updateUserProfileMethod = serviceType.GetMethod("UpdateUserProfile");
            Assert.IsNotNull(updateUserProfileMethod, "The UpdateUserProfile method was not found in the UserService.");
        }
        


        // // Test RegisterUser method
        // [Test]
        // public void Week7_Day2_RegisterUser_Creates_User_Successfully()
        // {
        //     ClearDatabase();

        //     var registrationData = new UserRegistrationDto
        //     {
        //         Username = "testuser",
        //         Email = "testuser@example.com",
        //         Password = "Test@123",
        //         FirstName = "Test",
        //         LastName = "User",
        //         Phone = "1234567890",
        //         Address = "Test Address",
        //         Role = UserRole.CUSTOMER
        //     };

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the RegisterUser method
        //     MethodInfo registerMethod = serviceType.GetMethod("RegisterUser");

        //     if (registerMethod != null)
        //     {
        //         // Create dependencies
        //         var passwordHasherType = typeof(IPasswordHasher<User>);
        //         var passwordHasher = new PasswordHasher<User>();
                
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the RegisterUser method
        //         object[] parameters = { registrationData };
        //         var result = (UserResponseDto)registerMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.AreEqual("testuser", result.Username);
        //         Assert.AreEqual("testuser@example.com", result.Email);
        //         Assert.AreEqual("Test", result.FirstName);
        //         Assert.AreEqual("User", result.LastName);

        //         // Verify it's saved in database
        //         var savedUser = _context.Users.FirstOrDefault(u => u.UserName == "testuser");
        //         Assert.IsNotNull(savedUser);
        //         Assert.AreEqual("testuser@example.com", savedUser.Email);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'RegisterUser' not found.");
        //     }
        // }

        // // Test GetUserById method
        // [Test]
        // public void Week7_Day2_GetUserById_Fetches_User_Successfully()
        // {
        //     ClearDatabase();

        //     // Create a user directly in the database
        //     var user = new User
        //     {
        //         UserName = "john_doe",
        //         Email = "john@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "John",
        //         LastName = "Doe",
        //         Phone = "9876543210",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.Add(user);
        //     _context.SaveChanges();

        //     long userId = user.Id;

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the GetUserById method
        //     MethodInfo getByIdMethod = serviceType.GetMethod("GetUserById");

        //     if (getByIdMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the GetUserById method
        //         object[] parameters = { userId };
        //         var result = (UserResponseDto)getByIdMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.AreEqual("john_doe", result.Username);
        //         Assert.AreEqual("john@example.com", result.Email);
        //         Assert.AreEqual("John", result.FirstName);
        //         Assert.AreEqual("Doe", result.LastName);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'GetUserById' not found.");
        //     }
        // }

        // // Test GetUserByUsername method
        // [Test]
        // public void Week7_Day2_GetUserByUsername_Fetches_User_Successfully()
        // {
        //     ClearDatabase();

        //     var user = new User
        //     {
        //         UserName = "jane_smith",
        //         Email = "jane@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Jane",
        //         LastName = "Smith",
        //         Phone = "5551234567",
        //         Role = UserRole.SELLER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.Add(user);
        //     _context.SaveChanges();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the GetUserByUsername method
        //     MethodInfo getByUsernameMethod = serviceType.GetMethod("GetUserByUsername");

        //     if (getByUsernameMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the GetUserByUsername method
        //         object[] parameters = { "jane_smith" };
        //         var result = (UserResponseDto)getByUsernameMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.AreEqual("jane_smith", result.Username);
        //         Assert.AreEqual("jane@example.com", result.Email);
        //         Assert.AreEqual(UserRole.SELLER, result.Role);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'GetUserByUsername' not found.");
        //     }
        // }

        // // Test GetAllUsers method
        // [Test]
        // public void Week7_Day2_GetAllUsers_Fetches_Users_Successfully()
        // {
        //     ClearDatabase();

        //     // Create multiple users
        //     var user1 = new User
        //     {
        //         UserName = "user1",
        //         Email = "user1@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "User",
        //         LastName = "One",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     var user2 = new User
        //     {
        //         UserName = "user2",
        //         Email = "user2@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "User",
        //         LastName = "Two",
        //         Role = UserRole.SELLER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.AddRange(user1, user2);
        //     _context.SaveChanges();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the GetAllUsers method
        //     MethodInfo getAllUsersMethod = serviceType.GetMethod("GetAllUsers");

        //     if (getAllUsersMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the GetAllUsers method
        //         object[] parameters = { 0, 10 };
        //         var result = (IEnumerable<UserResponseDto>)getAllUsersMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.GreaterOrEqual(result.Count(), 2);
        //         Assert.IsTrue(result.Any(u => u.Username == "user1"));
        //         Assert.IsTrue(result.Any(u => u.Username == "user2"));
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'GetAllUsers' not found.");
        //     }
        // }

        // // Test GetUsersByRole method
        // [Test]
        // public void Week7_Day2_GetUsersByRole_Fetches_Users_By_Role_Successfully()
        // {
        //     ClearDatabase();

        //     // Create users with different roles
        //     var seller1 = new User
        //     {
        //         UserName = "seller1",
        //         Email = "seller1@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Seller",
        //         LastName = "One",
        //         Role = UserRole.SELLER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     var seller2 = new User
        //     {
        //         UserName = "seller2",
        //         Email = "seller2@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Seller",
        //         LastName = "Two",
        //         Role = UserRole.SELLER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     var customer = new User
        //     {
        //         UserName = "customer1",
        //         Email = "customer1@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Customer",
        //         LastName = "One",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.AddRange(seller1, seller2, customer);
        //     _context.SaveChanges();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the GetUsersByRole method
        //     MethodInfo getUsersByRoleMethod = serviceType.GetMethod("GetUsersByRole");

        //     if (getUsersByRoleMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the GetUsersByRole method for SELLER role
        //         object[] parameters = { UserRole.SELLER };
        //         var result = (IEnumerable<UserResponseDto>)getUsersByRoleMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.AreEqual(2, result.Count());
        //         Assert.IsTrue(result.All(u => u.Role == UserRole.SELLER));
        //         Assert.IsTrue(result.Any(u => u.Username == "seller1"));
        //         Assert.IsTrue(result.Any(u => u.Username == "seller2"));
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'GetUsersByRole' not found.");
        //     }
        // }

        // // Test UpdateUserProfile method
        // [Test]
        // public void Week7_Day2_UpdateUserProfile_Updates_User_Successfully()
        // {
        //     ClearDatabase();

        //     var user = new User
        //     {
        //         UserName = "updatetest",
        //         Email = "updatetest@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Old",
        //         LastName = "Name",
        //         Phone = "1111111111",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.Add(user);
        //     _context.SaveChanges();

        //     long userId = user.Id;

        //     var updateDto = new UpdateUserDto
        //     {
        //         FirstName = "New",
        //         LastName = "Name",
        //         Phone = "2222222222",
        //         Address = "123 New Street"
        //     };

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the UpdateUserProfile method
        //     MethodInfo updateMethod = serviceType.GetMethod("UpdateUserProfile");

        //     if (updateMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the UpdateUserProfile method
        //         object[] parameters = { userId, updateDto };
        //         var result = (UserResponseDto)updateMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.AreEqual("New", result.FirstName);
        //         Assert.AreEqual("Name", result.LastName);
        //         Assert.AreEqual("2222222222", result.Phone);

        //         // Verify it's updated in database
        //         var updatedUser = _context.Users.Find(userId);
        //         Assert.IsNotNull(updatedUser);
        //         Assert.AreEqual("New", updatedUser.FirstName);
        //         Assert.AreEqual("Name", updatedUser.LastName);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'UpdateUserProfile' not found.");
        //     }
        // }

        // // Test UpdateUserRole method
        // [Test]
        // public void Week7_Day2_UpdateUserRole_Updates_Role_Successfully()
        // {
        //     ClearDatabase();

        //     var user = new User
        //     {
        //         UserName = "roletest",
        //         Email = "roletest@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Role",
        //         LastName = "Test",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.Add(user);
        //     _context.SaveChanges();

        //     long userId = user.Id;

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the UpdateUserRole method
        //     MethodInfo updateRoleMethod = serviceType.GetMethod("UpdateUserRole");

        //     if (updateRoleMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Invoke the UpdateUserRole method
        //         object[] parameters = { userId, UserRole.SELLER };
        //         var result = (UserResponseDto)updateRoleMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(result);
        //         Assert.AreEqual(UserRole.SELLER, result.Role);

        //         // Verify it's updated in database
        //         var updatedUser = _context.Users.Find(userId);
        //         Assert.IsNotNull(updatedUser);
        //         Assert.AreEqual(UserRole.SELLER, updatedUser.Role);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'UpdateUserRole' not found.");
        //     }
        // }

        // // Test UsernameExists method
        // [Test]
        // public void Week7_Day2_UsernameExists_Returns_True_When_Exists()
        // {
        //     ClearDatabase();

        //     var user = new User
        //     {
        //         UserName = "existinguser",
        //         Email = "existing@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Existing",
        //         LastName = "User",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.Add(user);
        //     _context.SaveChanges();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the UsernameExists method
        //     MethodInfo usernameExistsMethod = serviceType.GetMethod("UsernameExists");

        //     if (usernameExistsMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Check existing username
        //         object[] parameters1 = { "existinguser" };
        //         var result1 = (bool)usernameExistsMethod.Invoke(service, parameters1);
        //         Assert.IsTrue(result1);

        //         // Check non-existing username
        //         object[] parameters2 = { "nonexistinguser" };
        //         var result2 = (bool)usernameExistsMethod.Invoke(service, parameters2);
        //         Assert.IsFalse(result2);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'UsernameExists' not found.");
        //     }
        // }

        // // Test EmailExists method
        // [Test]
        // public void Week7_Day2_EmailExists_Returns_True_When_Exists()
        // {
        //     ClearDatabase();

        //     var user = new User
        //     {
        //         UserName = "emailtest",
        //         Email = "test@example.com",
        //         Password = "hashedpassword",
        //         FirstName = "Email",
        //         LastName = "Test",
        //         Role = UserRole.CUSTOMER,
        //         IsActive = true,
        //         CreatedAt = DateTime.UtcNow,
        //         Phone = "",
        //         Address = "",
        //         UpdatedAt = DateTime.UtcNow
        //     };

        //     _context.Users.Add(user);
        //     _context.SaveChanges();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.UserService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the EmailExists method
        //     MethodInfo emailExistsMethod = serviceType.GetMethod("EmailExists");

        //     if (emailExistsMethod != null)
        //     {
        //         var passwordHasher = new PasswordHasher<User>();
        //         var repositoryType = assembly.GetType("dotnetapp.Repositories.UserRepository");
        //         var repository = Activator.CreateInstance(repositoryType, _context);

        //         var service = Activator.CreateInstance(serviceType, _context, repository, passwordHasher);

        //         // Check existing email
        //         object[] parameters1 = { "test@example.com" };
        //         var result1 = (bool)emailExistsMethod.Invoke(service, parameters1);
        //         Assert.IsTrue(result1);

        //         // Check non-existing email
        //         object[] parameters2 = { "nonexisting@example.com" };
        //         var result2 = (bool)emailExistsMethod.Invoke(service, parameters2);
        //         Assert.IsFalse(result2);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'EmailExists' not found.");
        //     }
        // }

    }
}
