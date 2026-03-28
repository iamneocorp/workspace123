// Product API Check with methods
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


namespace dotnetapp.Week6Day5
{
    [TestFixture]
    public class Week6Day5Tests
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

        // Test CreateProductAsync method
        [Test]
        public async Task Week6_Day5_CreateProductAsync_Creates_Product_Successfully()
        {
            ClearDatabase();

            // First create a category for the product
            var category = new Category();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Electronics" },
                { "Description", "Electronic items" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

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

            var productData = new Dictionary<string, object>
            {
                { "Name", "Laptop" },
                { "Description", "High-performance laptop" },
                { "Price", 999.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 50 },
                { "ImageUrl", "https://8080-baaeebabdbae344933709adcabaadedbtwo.premiumproject.examly.io/laptop.jpg" },
                { "IsActive", true }
            };

            var product = new Product();
            foreach (var kvp in productData)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product, kvp.Value);
                }
            }

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ProductService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the CreateProductAsync method
            MethodInfo createProductMethod = serviceType.GetMethod("CreateProductAsync");

            if (createProductMethod != null)
            {
                // Create an instance of the service class
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the CreateProductAsync method
                object[] parameters = { product };
                var createdProduct = await (Task<Product>)createProductMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(createdProduct);
                Assert.AreEqual("Laptop", createdProduct.Name);
                Assert.AreEqual(999.99m, createdProduct.Price);
                Assert.AreEqual(50, createdProduct.StockQuantity);

                // Verify it's saved in database
                var savedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Name == "Laptop");
                Assert.IsNotNull(savedProduct);
                Assert.AreEqual("Laptop", savedProduct.Name);
            }
            else
            {
                Assert.Fail("Method 'CreateProductAsync' not found.");
            }
        }

        // Test GetProductByIdAsync method
        [Test]
        public async Task Week6_Day5_GetProductByIdAsync_Fetches_Product_By_Id_Successfully()
        {
            ClearDatabase();

            var category = new Category();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Books" },
                { "Description", "Books and literature" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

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

            var productData = new Dictionary<string, object>
            {
                { "Name", "Programming Book" },
                { "Description", "Learn C# programming" },
                { "Price", 49.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 100 },
                { "IsActive", true },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var product = new Product();
            foreach (var kvp in productData)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product, kvp.Value);
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            long productId = product.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ProductService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetProductByIdAsync method
            MethodInfo getProductByIdMethod = serviceType.GetMethod("GetProductByIdAsync");

            if (getProductByIdMethod != null)
            {
                // Create an instance of the service class
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the GetProductByIdAsync method
                object[] parameters = { productId };
                var retrievedProduct = await (Task<Product>)getProductByIdMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(retrievedProduct);
                Assert.AreEqual("Programming Book", retrievedProduct.Name);
                Assert.AreEqual(49.99m, retrievedProduct.Price);
            }
            else
            {
                Assert.Fail("Method 'GetProductByIdAsync' not found.");
            }
        }

        // Test UpdateProductAsync method
        // [Test]
        // public async Task Week6_Day5_UpdateProductAsync_Updates_Product_Successfully()
        // {
        //     ClearDatabase();

        //     var category = new Category();

        //     var categoryData = new Dictionary<string, object>
        //     {
        //         { "Name", "Gadgets" },
        //         { "Description", "Tech gadgets" },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     foreach (var kvp in categoryData)
        //     {
        //         var propertyInfo = typeof(Category).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(category, kvp.Value);
        //         }
        //     }

        //     _context.Categories.Add(category);
        //     await _context.SaveChangesAsync();

        //     var productData = new Dictionary<string, object>
        //     {
        //         { "Name", "Smartphone" },
        //         { "Description", "Latest smartphone" },
        //         { "Price", 699.99m },
        //         { "CategoryId", category.Id },
        //         { "StockQuantity", 30 },
        //         { "IsActive", true },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     var product = new Product();
        //     foreach (var kvp in productData)
        //     {
        //         var propertyInfo = typeof(Product).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(product, kvp.Value);
        //         }
        //     }

        //     _context.Products.Add(product);
        //     await _context.SaveChangesAsync();

        //     long productId = product.Id;

        //     // Update the product
        //     product.Name = "Premium Smartphone";
        //     product.Price = 799.99m;
        //     product.StockQuantity = 25;

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.ProductService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the UpdateProductAsync method
        //     MethodInfo updateProductMethod = serviceType.GetMethod("UpdateProductAsync");

        //     if (updateProductMethod != null)
        //     {
        //         // Create an instance of the service class
        //         // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
        //         var service = Activator.CreateInstance(serviceType, _context);

        //         // Invoke the UpdateProductAsync method
        //         object[] parameters = { productId, product };
        //         var updatedProduct = await (Task<Product>)updateProductMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(updatedProduct);
        //         Assert.AreEqual("Premium Smartphone", updatedProduct.Name);
        //         Assert.AreEqual(799.99m, updatedProduct.Price);
        //         Assert.AreEqual(25, updatedProduct.StockQuantity);

        //         // Verify it's updated in database
        //         var savedProduct = await _context.Products.FindAsync(productId);
        //         Assert.IsNotNull(savedProduct);
        //         Assert.AreEqual("Premium Smartphone", savedProduct.Name);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'UpdateProductAsync' not found.");
        //     }
        // }

        // Test DeleteProductAsync method
        [Test]
        public async Task Week6_Day5_DeleteProductAsync_Deletes_Product_Successfully()
        {
            ClearDatabase();
            var category = new Category();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Toys" },
                { "Description", "Toys for kids" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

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

            var productData = new Dictionary<string, object>
            {
                { "Name", "Action Figure" },
                { "Description", "Superhero action figure" },
                { "Price", 19.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 200 },
                { "IsActive", true },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var product = new Product();
            foreach (var kvp in productData)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product, kvp.Value);
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            long productId = product.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ProductService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the DeleteProductAsync method
            MethodInfo deleteProductMethod = serviceType.GetMethod("DeleteProductAsync");

            if (deleteProductMethod != null)
            {
                // Create an instance of the service class
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the DeleteProductAsync method
                object[] parameters = { productId };
                var result = await (Task<bool>)deleteProductMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsTrue(result);

                // Verify it's deleted from database
                var deletedProduct = await _context.Products.FindAsync(productId);
                Assert.IsNull(deletedProduct);
            }
            else
            {
                Assert.Fail("Method 'DeleteProductAsync' not found.");
            }
        }

        // Test SearchProductsAsync method
        // [Test]
        // public async Task Week6_Day5_SearchProductsAsync_Searches_Products_Successfully()
        // {
        //     ClearDatabase();

        //     var category = new Category();

        //     var categoryData = new Dictionary<string, object>
        //     {
        //         { "Name", "Electronics" },
        //         { "Description", "Electronic devices" },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     foreach (var kvp in categoryData)
        //     {
        //         var propertyInfo = typeof(Category).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(category, kvp.Value);
        //         }
        //     }
        //     _context.Categories.Add(category);
        //     await _context.SaveChangesAsync();

        //     // Create test products
        //     var productData1 = new Dictionary<string, object>
        //     {
        //         { "Name", "Wireless Mouse" },
        //         { "Description", "Ergonomic wireless mouse" },
        //         { "Price", 29.99m },
        //         { "CategoryId", category.Id },
        //         { "StockQuantity", 150 },
        //         { "IsActive", true },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     var productData2 = new Dictionary<string, object>
        //     {
        //         { "Name", "Keyboard" },
        //         { "Description", "Mechanical keyboard" },
        //         { "Price", 89.99m },
        //         { "CategoryId", category.Id },
        //         { "StockQuantity", 75 },
        //         { "IsActive", true },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     var product1 = new Product();
        //     foreach (var kvp in productData1)
        //     {
        //         var propertyInfo = typeof(Product).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(product1, kvp.Value);
        //         }
        //     }

        //     var product2 = new Product();
        //     foreach (var kvp in productData2)
        //     {
        //         var propertyInfo = typeof(Product).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(product2, kvp.Value);
        //         }
        //     }

        //     _context.Products.Add(product1);
        //     _context.Products.Add(product2);
        //     await _context.SaveChangesAsync();

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.ProductService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the SearchProductsAsync method
        //     MethodInfo searchProductsMethod = serviceType.GetMethod("SearchProductsAsync");

        //     if (searchProductsMethod != null)
        //     {
        //         // Create an instance of the service class
        //         // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
        //         var service = Activator.CreateInstance(serviceType, _context);

        //         // Search for "Mouse"
        //         object[] parameters = { "Mouse", null, null, null };
        //         var searchResults = await (Task<IEnumerable<Product>>)searchProductsMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(searchResults);
        //         Assert.AreEqual(1, searchResults.Count());
        //         Assert.AreEqual("Wireless Mouse", searchResults.First().Name);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'SearchProductsAsync' not found.");
        //     }
        // }

        // Test GetProductsByCategoryAsync method
        [Test]
        public async Task Week6_Day5_GetProductsByCategoryAsync_Fetches_Products_By_Category_Successfully()
        {
            ClearDatabase();
            var category = new Category();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Sports" },
                { "Description", "Sports equipment" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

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

            // Create test products
            var productData1 = new Dictionary<string, object>
            {
                { "Name", "Tennis Racket" },
                { "Description", "Professional tennis racket" },
                { "Price", 149.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 40 },
                { "IsActive", true },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var productData2 = new Dictionary<string, object>
            {
                { "Name", "Football" },
                { "Description", "Official size football" },
                { "Price", 39.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 80 },
                { "IsActive", true },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var product1 = new Product();
            foreach (var kvp in productData1)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product1, kvp.Value);
                }
            }

            var product2 = new Product();
            foreach (var kvp in productData2)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product2, kvp.Value);
                }
            }

            _context.Products.Add(product1);
            _context.Products.Add(product2);
            await _context.SaveChangesAsync();

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ProductService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the GetProductsByCategoryAsync method
            MethodInfo getProductsByCategoryMethod = serviceType.GetMethod("GetProductsByCategoryAsync");

            if (getProductsByCategoryMethod != null)
            {
                // Create an instance of the service class
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Get products by category
                object[] parameters = { category.Id };
                var categoryProducts = await (Task<IEnumerable<Product>>)getProductsByCategoryMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(categoryProducts);
                Assert.AreEqual(2, categoryProducts.Count());
                Assert.IsTrue(categoryProducts.Any(p => p.Name == "Tennis Racket"));
                Assert.IsTrue(categoryProducts.Any(p => p.Name == "Football"));
            }
            else
            {
                Assert.Fail("Method 'GetProductsByCategoryAsync' not found.");
            }
        }

        // Test UpdateProductStockAsync method
        // [Test]
        // public async Task Week6_Day5_UpdateProductStockAsync_Updates_Stock_Successfully()
        // {
        //     ClearDatabase();
        //     var category = new Category();

        //     var categoryData = new Dictionary<string, object>
        //     {
        //         { "Name", "Clothing" },
        //         { "Description", "Apparel and clothing" },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     foreach (var kvp in categoryData)
        //     {
        //         var propertyInfo = typeof(Category).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(category, kvp.Value);
        //         }
        //     }

        //     _context.Categories.Add(category);
        //     await _context.SaveChangesAsync();

        //     var productData = new Dictionary<string, object>
        //     {
        //         { "Name", "T-Shirt" },
        //         { "Description", "Cotton T-Shirt" },
        //         { "Price", 19.99m },
        //         { "CategoryId", category.Id },
        //         { "StockQuantity", 100 },
        //         { "IsActive", true },
        //         { "CreatedAt", DateTime.UtcNow },
        //         { "UpdatedAt", DateTime.UtcNow }
        //     };

        //     var product = new Product();
        //     foreach (var kvp in productData)
        //     {
        //         var propertyInfo = typeof(Product).GetProperty(kvp.Key);
        //         if (propertyInfo != null)
        //         {
        //             propertyInfo.SetValue(product, kvp.Value);
        //         }
        //     }

        //     _context.Products.Add(product);
        //     await _context.SaveChangesAsync();

        //     long productId = product.Id;
        //     int newStock = 150;

        //     // Load assembly and service type
        //     string assemblyName = "dotnetapp";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     string serviceName = "dotnetapp.Services.ProductService";
        //     Type serviceType = assembly.GetType(serviceName);

        //     // Get the UpdateProductStockAsync method
        //     MethodInfo updateStockMethod = serviceType.GetMethod("UpdateProductStockAsync");

        //     if (updateStockMethod != null)
        //     {
        //         // Create an instance of the service class
        //         // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
        //         var service = Activator.CreateInstance(serviceType, _context);

        //         // Invoke the UpdateProductStockAsync method
        //         object[] parameters = { productId, newStock };
        //         var updatedProduct = await (Task<Product>)updateStockMethod.Invoke(service, parameters);

        //         // Assertions
        //         Assert.IsNotNull(updatedProduct);
        //         Assert.AreEqual(150, updatedProduct.StockQuantity);

        //         // Verify it's updated in database
        //         var savedProduct = await _context.Products.FindAsync(productId);
        //         Assert.IsNotNull(savedProduct);
        //         Assert.AreEqual(150, savedProduct.StockQuantity);
        //     }
        //     else
        //     {
        //         Assert.Fail("Method 'UpdateProductStockAsync' not found.");
        //     }
        // }

        // Test ActivateProductAsync method
        [Test]
        public async Task Week6_Day5_ActivateProductAsync_Activates_Product_Successfully()
        {
            ClearDatabase();

            var category = new Category();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Accessories" },
                { "Description", "Product accessories" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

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

            var productData = new Dictionary<string, object>
            {
                { "Name", "Phone Case" },
                { "Description", "Protective phone case" },
                { "Price", 14.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 200 },
                { "IsActive", false },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var product = new Product();
            foreach (var kvp in productData)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product, kvp.Value);
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            long productId = product.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ProductService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the ActivateProductAsync method
            MethodInfo activateProductMethod = serviceType.GetMethod("ActivateProductAsync");

            if (activateProductMethod != null)
            {
                // Create an instance of the service class
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the ActivateProductAsync method
                object[] parameters = { productId };
                var activatedProduct = await (Task<Product>)activateProductMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(activatedProduct);
                Assert.IsTrue(activatedProduct.IsActive);

                // Verify it's activated in database
                var savedProduct = await _context.Products.FindAsync(productId);
                Assert.IsNotNull(savedProduct);
                Assert.IsTrue(savedProduct.IsActive);
            }
            else
            {
                Assert.Fail("Method 'ActivateProductAsync' not found.");
            }
        }

        // Test DeactivateProductAsync method
        [Test]
        public async Task Week6_Day5_DeactivateProductAsync_Deactivates_Product_Successfully()
        {
            ClearDatabase();

            var category = new Category();

            var categoryData = new Dictionary<string, object>
            {
                { "Name", "Home" },
                { "Description", "Home products" },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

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

            var productData = new Dictionary<string, object>
            {
                { "Name", "Coffee Maker" },
                { "Description", "Automatic coffee maker" },
                { "Price", 79.99m },
                { "CategoryId", category.Id },
                { "StockQuantity", 25 },
                { "IsActive", true },
                { "CreatedAt", DateTime.UtcNow },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var product = new Product();
            foreach (var kvp in productData)
            {
                var propertyInfo = typeof(Product).GetProperty(kvp.Key);
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(product, kvp.Value);
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            long productId = product.Id;

            // Load assembly and service type
            string assemblyName = "dotnetapp";
            Assembly assembly = Assembly.Load(assemblyName);
            string serviceName = "dotnetapp.Services.ProductService";
            Type serviceType = assembly.GetType(serviceName);

            // Get the DeactivateProductAsync method
            MethodInfo deactivateProductMethod = serviceType.GetMethod("DeactivateProductAsync");

            if (deactivateProductMethod != null)
            {
                // Create an instance of the service class
                // var loggerMock = Activator.CreateInstance(typeof(Microsoft.Extensions.Logging.Abstractions.NullLogger<ProductService>));
                var service = Activator.CreateInstance(serviceType, _context);

                // Invoke the DeactivateProductAsync method
                object[] parameters = { productId };
                var deactivatedProduct = await (Task<Product>)deactivateProductMethod.Invoke(service, parameters);

                // Assertions
                Assert.IsNotNull(deactivatedProduct);
                Assert.IsFalse(deactivatedProduct.IsActive);

                // Verify it's deactivated in database
                var savedProduct = await _context.Products.FindAsync(productId);
                Assert.IsNotNull(savedProduct);
                Assert.IsFalse(savedProduct.IsActive);
            }
            else
            {
                Assert.Fail("Method 'DeactivateProductAsync' not found.");
            }
        }

}
}

