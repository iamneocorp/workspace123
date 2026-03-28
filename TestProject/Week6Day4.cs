// Category API Check with methods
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


namespace dotnetapp.Week6Day4
{
    [TestFixture]
    public class Week6Day4Tests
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

        // Test GetAllCategoriesAsync method
        [Test]
        public async Task Week6_Day4_GetAllCategoriesAsync_Fetches_All_Categories_Successfully()
        {
            ClearDatabase();

            // Create test categories
            var categoryData1 = new Dictionary<string, object>
            {
                { "Name", "Electronics" },
                { "Description", "Electronic items and gadgets" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/electronics.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var categoryData2 = new Dictionary<string, object>
            {
                { "Name", "Clothing" },
                { "Description", "Fashion and apparel" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/clothing.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var category1 = new Category();
            foreach (var kvp in categoryData1)
            {
                var propertyInfo = typeof(Category).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(category1, kvp.Value);
                }
            }

            var category2 = new Category();
            foreach (var kvp in categoryData2)
            {
                var propertyInfo = typeof(Category).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(category2, kvp.Value);
                }
            }

            _context.Categories.Add(category1);
            _context.Categories.Add(category2);
            await _context.SaveChangesAsync();

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.CategoryService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetAllCategoriesAsync method
            MethodInfo getAllCategoriesMethod = serviceType.GetMethod("GetAllCategoriesAsync");

            if (getAllCategoriesMethod != null)
            {
                // Create an instance of the service class
                // var loggerType = typeof(ILogger<CategoryService>);
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<CategoryService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the GetAllCategoriesAsync method
                var retrievedCategories = await (Task<IEnumerable<Category>>)getAllCategoriesMethod.Invoke(service, null);

                // Assertions
                Assert.IsNotNull(retrievedCategories);
                Assert.AreEqual(2, retrievedCategories.Count());

                var categoryList = retrievedCategories.ToList();
                Assert.IsTrue(categoryList.Any(c => c.Name == "Electronics"));
                Assert.IsTrue(categoryList.Any(c => c.Name == "Clothing"));
            }
            else
            {
                Assert.Fail("Method 'GetAllCategoriesAsync' not found.");
            }
        }

        // Test CreateCategoryAsync method
        [Test]
        public async Task Week6_Day4_CreateCategoryAsync_Creates_Category_Successfully()
        {
            ClearDatabase();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Books" },
                { "Description", "Books and literature" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/books.jpg" }
            };

            var category = new Category();
            foreach (var kvp in categoryData)
            {
                var propertyInfo = typeof(Category).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(category, kvp.Value);
                }
            }

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.CategoryService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the CreateCategoryAsync method
            MethodInfo createCategoryMethod = serviceType.GetMethod("CreateCategoryAsync");

            if (createCategoryMethod != null)
            {
                // Create an instance of the service class
                // var loggerType = typeof(ILogger<CategoryService>);
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<CategoryService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the CreateCategoryAsync method
                object[] parameters = { category };
                var createdCategory = await (Task<Category>)createCategoryMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(createdCategory);
                Assert.AreEqual("Books", createdCategory.Name);
                Assert.AreEqual("Books and literature", createdCategory.Description);

                // Verify it's saved in database
                var savedCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Books");
                Assert.IsNotNull(savedCategory);
                Assert.AreEqual("Books", savedCategory.Name);
            }
            else
            {
                Assert.Fail("Method 'CreateCategoryAsync' not found.");
            }
        }

        // Test GetCategoryByIdAsync method
        [Test]
        public async Task Week6_Day4_GetCategoryByIdAsync_Fetches_Category_By_Id_Successfully()
        {
            ClearDatabase();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Sports" },
                { "Description", "Sports equipment and gear" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/sports.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var category = new Category();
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

            long categoryId = category.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.CategoryService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetCategoryByIdAsync method
            MethodInfo getCategoryByIdMethod = serviceType.GetMethod("GetCategoryByIdAsync");

            if (getCategoryByIdMethod != null)
            {
                // Create an instance of the service class
                // var loggerType = typeof(ILogger<CategoryService>);
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<CategoryService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the GetCategoryByIdAsync method
                object[] parameters = { categoryId };
                var retrievedCategory = await (Task<Category>)getCategoryByIdMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(retrievedCategory);
                Assert.AreEqual("Sports", retrievedCategory.Name);
                Assert.AreEqual("Sports equipment and gear", retrievedCategory.Description);
            }
            else
            {
                Assert.Fail("Method 'GetCategoryByIdAsync' not found.");
            }
        }

        // Test UpdateCategoryAsync method
        [Test]
        public async Task Week6_Day4_UpdateCategoryAsync_Updates_Category_Successfully()
        {
            ClearDatabase();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Toys" },
                { "Description", "Toys and games" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/toys.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var category = new Category();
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

            long categoryId = category.Id;

            // Update the category
            category.Name = "Kids Toys";
            category.Description = "Toys and games for children";

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.CategoryService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the UpdateCategoryAsync method
            MethodInfo updateCategoryMethod = serviceType.GetMethod("UpdateCategoryAsync");

            if (updateCategoryMethod != null)
            {
                // Create an instance of the service class
                // var loggerType = typeof(ILogger<CategoryService>);
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<CategoryService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the UpdateCategoryAsync method
                object[] parameters = { categoryId, category };
                var updatedCategory = await (Task<Category>)updateCategoryMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(updatedCategory);
                Assert.AreEqual("Kids Toys", updatedCategory.Name);
                Assert.AreEqual("Toys and games for children", updatedCategory.Description);

                // Verify it's updated in database
                var savedCategory = await _context.Categories.FindAsync(categoryId);
                Assert.IsNotNull(savedCategory);
                Assert.AreEqual("Kids Toys", savedCategory.Name);
            }
            else
            {
                Assert.Fail("Method 'UpdateCategoryAsync' not found.");
            }
        }

        // Test DeleteCategoryAsync method
        [Test]
        public async Task Week6_Day4_DeleteCategoryAsync_Deletes_Category_Successfully()
        {
            ClearDatabase();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Furniture" },
                { "Description", "Home and office furniture" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/furniture.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var category = new Category();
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

            long categoryId = category.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.CategoryService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the DeleteCategoryAsync method
            MethodInfo deleteCategoryMethod = serviceType.GetMethod("DeleteCategoryAsync");

            if (deleteCategoryMethod != null)
            {
                // Create an instance of the service class
                // var loggerType = typeof(ILogger<CategoryService>);
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<CategoryService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the DeleteCategoryAsync method
                object[] parameters = { categoryId };
                var result = await (Task<bool>)deleteCategoryMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsTrue(result);

                // Verify it's deleted from database
                var deletedCategory = await _context.Categories.FindAsync(categoryId);
                Assert.IsNull(deletedCategory);
            }
            else
            {
                Assert.Fail("Method 'DeleteCategoryAsync' not found.");
            }
        }

        // Test SearchCategoriesAsync method
        [Test]
        public async Task Week6_Day4_SearchCategoriesAsync_Searches_Categories_Successfully()
        {
            ClearDatabase();

            // Create test categories
            var categoryData1 = new Dictionary<string, object>
            {
                { "Name", "Mobile Phones" },
                { "Description", "Smartphones and feature phones" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/phones.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var categoryData2 = new Dictionary<string, object>
            {
                { "Name", "Laptops" },
                { "Description", "Computers and laptops" },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/laptops.jpg" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var category1 = new Category();
            foreach (var kvp in categoryData1)
            {
                var propertyInfo = typeof(Category).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(category1, kvp.Value);
                }
            }

            var category2 = new Category();
            foreach (var kvp in categoryData2)
            {
                var propertyInfo = typeof(Category).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(category2, kvp.Value);
                }
            }

            _context.Categories.Add(category1);
            _context.Categories.Add(category2);
            await _context.SaveChangesAsync();

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.CategoryService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the SearchCategoriesAsync method
            MethodInfo searchCategoriesMethod = serviceType.GetMethod("SearchCategoriesAsync");

            if (searchCategoriesMethod != null)
            {
                // Create an instance of the service class
                // var loggerType = typeof(ILogger<CategoryService>);
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<CategoryService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Search for "Mobile"
                object[] parameters = { "Mobile" };
                var searchResults = await (Task<IEnumerable<Category>>)searchCategoriesMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(searchResults);
                Assert.AreEqual(1, searchResults.Count());
                Assert.AreEqual("Mobile Phones", searchResults.First().Name);
            }
            else
            {
                Assert.Fail("Method 'SearchCategoriesAsync' not found.");
            }
        }

}
}

