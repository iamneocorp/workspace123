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
using Microsoft.Extensions.Logging;


namespace dotnetapp.Week6Day3
{
    [TestFixture]
    public class Week6Day3Tests
    {

        private HttpClient _httpClient;

        [SetUp]
        public void Setup()
        {
           
             _httpClient = new HttpClient();
             _httpClient.BaseAddress = new Uri("http://localhost:8080");

        }

        [Test]
        public void Week6_Day3_Should_have_Category_Class_In_Models()
        {
            // Arrange
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Category";
            Assembly assembly = Assembly.Load(assemblyName);
            Type CategoryType = assembly.GetType(typeName);
            Assert.IsNotNull(CategoryType, $"Category Class '{typeName}' not found.");
        }

        [Test]
        public void Week6_Day3_Should_have_Product_Class_In_Models()
        {
            // Arrange
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Product";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            Assert.IsNotNull(ProductType, $"Product Class '{typeName}' not found.");
        }

        [Test]
        public void Week6_Day3_Should_have_Review_Class_In_Models()
        {
            // Arrange
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Review";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            Assert.IsNotNull(ProductType, $"Product Class '{typeName}' not found.");
        }

        //This test will check the Category class has the property Id is present and it should be Integer datatype
        // [Test]
        // public void Week6_Day3_Category_Properties_Id_ReturnExpectedDataTypes_long()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Category";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type CategoryType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = CategoryType.GetProperty("Id");
        //     Assert.IsNotNull(propertyInfo, "The property 'Id' was not found on the Category class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(long), propertyType, "The data type of 'Id' property is not as expected (int).");
        // }

        [Test]
        public void Week6_Day3_Category_Properties_Name_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Category";
            Assembly assembly = Assembly.Load(assemblyName);
            Type CategoryType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = CategoryType.GetProperty("Name");
            Assert.IsNotNull(propertyInfo, "The property 'Name' was not found on the Category class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'Name' property is not as expected (string).");
        }


        // ==================== Category Model Tests ====================

        // Test to verify Category model properties existence and types
        [Test]
        public void Week6_Day3_Category_Properties_Description_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Category";
            Assembly assembly = Assembly.Load(assemblyName);
            Type CategoryType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = CategoryType.GetProperty("Description");
            Assert.IsNotNull(propertyInfo, "The property 'Description' was not found on the Category class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'Description' property is not as expected (string).");
        }

        [Test]
        public void Week6_Day3_Category_Properties_ImageUrl_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Category";
            Assembly assembly = Assembly.Load(assemblyName);
            Type CategoryType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = CategoryType.GetProperty("ImageUrl");
            Assert.IsNotNull(propertyInfo, "The property 'ImageUrl' was not found on the Category class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'ImageUrl' property is not as expected (string).");
        }

        // [Test]
        // public void Week6_Day3_Category_Properties_CreatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Category";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type CategoryType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = CategoryType.GetProperty("CreatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'CreatedAt' was not found on the Category class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(DateTime), propertyType, "The data type of 'CreatedAt' property is not as expected (DateTime).");
        // }

        // [Test]
        // public void Week6_Day3_Category_Properties_UpdatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Category";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type CategoryType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = CategoryType.GetProperty("UpdatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'UpdatedAt' was not found on the Category class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(DateTime), propertyType, "The data type of 'UpdatedAt' property is not as expected (DateTime).");
        // }

        // // Test to verify CategoryService exists
        // [Test]
        // public void Week6_Day3_Should_have_CategoryService_Class_In_Services()
        // {
        //     string assemblyName = "dotnetapp";
        //     string typeName = "dotnetapp.Services.CategoryService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type CategoryServiceType = assembly.GetType(typeName);
        //     Assert.IsNotNull(CategoryServiceType, $"CategoryService Class '{typeName}' not found.");
        // }

        // ==================== Product Model Tests ====================

        // Test to verify Product model properties existence and types
        [Test]
        public void Week6_Day3_Product_Properties_Price_ReturnExpectedDataTypes_decimal()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Product";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ProductType.GetProperty("Price");
            Assert.IsNotNull(propertyInfo, "The property 'Price' was not found on the Product class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(decimal), propertyType, "The data type of 'Price' property is not as expected (decimal).");
        }

        [Test]
        public void Week6_Day3_Product_Properties_StockQuantity_ReturnExpectedDataTypes_int()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Product";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ProductType.GetProperty("StockQuantity");
            Assert.IsNotNull(propertyInfo, "The property 'StockQuantity' was not found on the Product class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(int), propertyType, "The data type of 'StockQuantity' property is not as expected (int).");
        }

        [Test]
        public void Week6_Day3_Product_Properties_Rating_ReturnExpectedDataTypes_double()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Product";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ProductType.GetProperty("Rating");
            Assert.IsNotNull(propertyInfo, "The property 'Rating' was not found on the Product class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(double), propertyType, "The data type of 'Rating' property is not as expected (double).");
        }

        [Test]
        public void Week6_Day3_Product_Properties_IsActive_ReturnExpectedDataTypes_bool()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Product";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ProductType.GetProperty("IsActive");
            Assert.IsNotNull(propertyInfo, "The property 'IsActive' was not found on the Product class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(bool), propertyType, "The data type of 'IsActive' property is not as expected (bool).");
        }

        [Test]
        public void Week6_Day3_Product_Properties_CategoryId_ReturnExpectedDataTypes_long()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Product";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ProductType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ProductType.GetProperty("CategoryId");
            Assert.IsNotNull(propertyInfo, "The property 'CategoryId' was not found on the Product class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(long), propertyType, "The data type of 'CategoryId' property is not as expected (long).");
        }

        // // Test to verify ProductService exists
        // [Test]
        // public void Week6_Day3_Should_have_ProductService_Class_In_Services()
        // {
        //     string assemblyName = "dotnetapp";
        //     string typeName = "dotnetapp.Services.ProductService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type ProductServiceType = assembly.GetType(typeName);
        //     Assert.IsNotNull(ProductServiceType, $"ProductService Class '{typeName}' not found.");
        // }

        // in the same manner give for review models

        // [Test]
        // public void Week6_Day3_Review_Properties_Id_ReturnExpectedDataTypes_long()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Review";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type ReviewType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = ReviewType.GetProperty("Id");
        //     Assert.IsNotNull(propertyInfo, "The property 'Id' was not found on the Review class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(long), propertyType, "The data type of 'Id' property is not as expected (int).");
        // }

        [Test]
        public void Week6_Day3_Review_Properties_ProductId_ReturnExpectedDataTypes_long()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Review";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ReviewType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ReviewType.GetProperty("ProductId");
            Assert.IsNotNull(propertyInfo, "The property 'ProductId' was not found on the Review class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(long), propertyType, "The data type of 'ProductId' property is not as expected (int).");
        }

        // [Test]
        // public void Week6_Day3_Review_Properties_UserId_ReturnExpectedDataTypes_int()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Review";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type ReviewType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = ReviewType.GetProperty("UserId");
        //     Assert.IsNotNull(propertyInfo, "The property 'UserId' was not found on the Review class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(long), propertyType, "The data type of 'UserId' property is not as expected (int).");
        // }

        [Test]
        public void Week6_Day3_Review_Properties_Rating_ReturnExpectedDataTypes_int()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Review";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ReviewType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ReviewType.GetProperty("Rating");
            Assert.IsNotNull(propertyInfo, "The property 'Rating' was not found on the Review class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(int), propertyType, "The data type of 'Rating' property is not as expected (int).");
        }

        [Test]
        public void Week6_Day3_Review_Properties_Comment_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Review";
            Assembly assembly = Assembly.Load(assemblyName);
            Type ReviewType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = ReviewType.GetProperty("Comment");
            Assert.IsNotNull(propertyInfo, "The property 'Comment' was not found on the Review class.");
            Type propertyType = propertyInfo.PropertyType;
            Assert.AreEqual(typeof(string), propertyType, "The data type of 'Comment' property is not as expected (string).");
        }

        // [Test]
        // public void Week6_Day3_Review_Properties_CreatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Review";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type ReviewType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = ReviewType.GetProperty("CreatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'CreatedAt' was not found on the Review class.");
        //     Type propertyType = propertyInfo.PropertyType;
        //     Assert.AreEqual(typeof(DateTime), propertyType, "The data type of 'CreatedAt' property is not as expected (DateTime).");
        // }

    }
}

