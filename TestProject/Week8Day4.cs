// Order and Cart Module Tests - Model Properties, Controllers and Service Methods
// using dotnetapp2.Data;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Linq;
using System.Reflection;
// using dotnetapp2.Services;
using System;
using System.Threading.Tasks;


namespace dotnetapp2.Week8Day4
{
    [TestFixture]
    public class Week8Day4Tests
    {
        // private AppDbContext _context;

        [SetUp]
        public void Setup()
        {
            // var options = new DbContextOptionsBuilder<AppDbContext>()
            //     .UseInMemoryDatabase(databaseName: "TestDatabase")
            //     .Options;
            // _context = new AppDbContext(options);
        }

        
        // ========================= ORDER MODEL TESTS =========================

        // [Test]
        // public void Week8_Day4_Order_Model_Exists()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Order";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type orderType = assembly.GetType(typeName);
        //     Assert.IsNotNull(orderType, "The Order model was not found in the assembly.");
        // }

        // [Test]
        // public void Week8_Day4_Order_Properties_Id_ReturnExpectedDataTypes_long()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Order";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type orderType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = orderType.GetProperty("Id");
        //     Assert.IsNotNull(propertyInfo, "The property 'Id' was not found on the Order model.");
        //     Assert.AreEqual(typeof(long), propertyInfo.PropertyType, "The property 'Id' is not of type long.");
        // }

        [Test]
        public void Week8_Day4_Order_Properties_UserId_ReturnExpectedDataTypes_long()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Order";
            Assembly assembly = Assembly.Load(assemblyName);
            Type orderType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = orderType.GetProperty("UserId");
            Assert.IsNotNull(propertyInfo, "The property 'UserId' was not found on the Order model.");
            Assert.AreEqual(typeof(long), propertyInfo.PropertyType, "The property 'UserId' is not of type long.");
        }

        [Test]
        public void Week8_Day4_Order_Properties_TotalAmount_ReturnExpectedDataTypes_decimal()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Order";
            Assembly assembly = Assembly.Load(assemblyName);
            Type orderType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = orderType.GetProperty("TotalAmount");
            Assert.IsNotNull(propertyInfo, "The property 'TotalAmount' was not found on the Order model.");
            Assert.AreEqual(typeof(decimal), propertyInfo.PropertyType, "The property 'TotalAmount' is not of type decimal.");
        }

        [Test]
        public void Week8_Day4_Order_Properties_Status_ReturnExpectedDataTypes_Enum()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Order";
            Assembly assembly = Assembly.Load(assemblyName);
            Type orderType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = orderType.GetProperty("Status");
            Assert.IsNotNull(propertyInfo, "The property 'Status' was not found on the Order model.");
            Assert.IsTrue(propertyInfo.PropertyType.IsEnum, "The property 'Status' is not an Enum type.");
        }

        [Test]
        public void Week8_Day4_Order_Properties_ShippingAddress_ReturnExpectedDataTypes_string()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Order";
            Assembly assembly = Assembly.Load(assemblyName);
            Type orderType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = orderType.GetProperty("ShippingAddress");
            Assert.IsNotNull(propertyInfo, "The property 'ShippingAddress' was not found on the Order model.");
            Assert.AreEqual(typeof(string), propertyInfo.PropertyType, "The property 'ShippingAddress' is not of type string.");
        }

        // [Test]
        // public void Week8_Day4_Order_Properties_CreatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Order";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type orderType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = orderType.GetProperty("CreatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'CreatedAt' was not found on the Order model.");
        //     Assert.AreEqual(typeof(DateTime), propertyInfo.PropertyType, "The property 'CreatedAt' is not of type DateTime.");
        // }

        // [Test]
        // public void Week8_Day4_Order_Properties_UpdatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Order";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type orderType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = orderType.GetProperty("UpdatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'UpdatedAt' was not found on the Order model.");
        //     Assert.AreEqual(typeof(DateTime), propertyInfo.PropertyType, "The property 'UpdatedAt' is not of type DateTime.");
        // }

        // [Test]
        // public void Week8_Day4_OrderStatus_Enum_Has_Expected_Values()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.OrderStatus";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type enumType = assembly.GetType(typeName);
        //     Assert.IsNotNull(enumType, "The OrderStatus enum was not found in the assembly.");
        //     Assert.IsTrue(enumType.IsEnum, "OrderStatus is not an enum type.");

        //     var values = Enum.GetNames(enumType);
        //     Assert.Contains("PENDING", values, "OrderStatus enum should contain PENDING.");
        //     Assert.Contains("CONFIRMED", values, "OrderStatus enum should contain CONFIRMED.");
        //     Assert.Contains("PACKED", values, "OrderStatus enum should contain PACKED.");
        //     Assert.Contains("SHIPPED", values, "OrderStatus enum should contain SHIPPED.");
        //     Assert.Contains("DELIVERED", values, "OrderStatus enum should contain DELIVERED.");
        //     Assert.Contains("CANCELLED", values, "OrderStatus enum should contain CANCELLED.");
        // }

        // ========================= CART MODEL TESTS =========================

        // [Test]
        // public void Week8_Day4_Cart_Model_Exists()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Cart";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type cartType = assembly.GetType(typeName);
        //     Assert.IsNotNull(cartType, "The Cart model was not found in the assembly.");
        // }

        // [Test]
        // public void Week8_Day4_Cart_Properties_Id_ReturnExpectedDataTypes_long()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Cart";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type cartType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = cartType.GetProperty("Id");
        //     Assert.IsNotNull(propertyInfo, "The property 'Id' was not found on the Cart model.");
        //     Assert.AreEqual(typeof(long), propertyInfo.PropertyType, "The property 'Id' is not of type long.");
        // }

        [Test]
        public void Week8_Day4_Cart_Properties_UserId_ReturnExpectedDataTypes_long()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Cart";
            Assembly assembly = Assembly.Load(assemblyName);
            Type cartType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = cartType.GetProperty("UserId");
            Assert.IsNotNull(propertyInfo, "The property 'UserId' was not found on the Cart model.");
            Assert.AreEqual(typeof(long), propertyInfo.PropertyType, "The property 'UserId' is not of type long.");
        }

        [Test]
        public void Week8_Day4_Cart_Properties_TotalAmount_ReturnExpectedDataTypes_decimal()
        {
            string assemblyName = "CommonLibrary";
            string typeName = "CommonLibrary.Models.Cart";
            Assembly assembly = Assembly.Load(assemblyName);
            Type cartType = assembly.GetType(typeName);
            PropertyInfo propertyInfo = cartType.GetProperty("TotalAmount");
            Assert.IsNotNull(propertyInfo, "The property 'TotalAmount' was not found on the Cart model.");
            Assert.AreEqual(typeof(decimal), propertyInfo.PropertyType, "The property 'TotalAmount' is not of type decimal.");
        }

        // [Test]
        // public void Week8_Day4_Cart_Properties_CreatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Cart";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type cartType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = cartType.GetProperty("CreatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'CreatedAt' was not found on the Cart model.");
        //     Assert.AreEqual(typeof(DateTime), propertyInfo.PropertyType, "The property 'CreatedAt' is not of type DateTime.");
        // }

        // [Test]
        // public void Week8_Day4_Cart_Properties_UpdatedAt_ReturnExpectedDataTypes_DateTime()
        // {
        //     string assemblyName = "CommonLibrary";
        //     string typeName = "CommonLibrary.Models.Cart";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type cartType = assembly.GetType(typeName);
        //     PropertyInfo propertyInfo = cartType.GetProperty("UpdatedAt");
        //     Assert.IsNotNull(propertyInfo, "The property 'UpdatedAt' was not found on the Cart model.");
        //     Assert.AreEqual(typeof(DateTime), propertyInfo.PropertyType, "The property 'UpdatedAt' is not of type DateTime.");
        // }

        // ========================= CONTROLLER EXISTENCE TESTS =========================

        // [Test]
        // public void Week8_Day4_OrderController_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Controllers.OrderController";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type controllerType = assembly.GetType(typeName);
        //     Assert.IsNotNull(controllerType, "The OrderController was not found in the assembly.");
        // }

        // [Test]
        // public void Week8_Day4_CartController_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Controllers.CartController";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type controllerType = assembly.GetType(typeName);
        //     Assert.IsNotNull(controllerType, "The CartController was not found in the assembly.");
        // }

        // ========================= SERVICE EXISTENCE TESTS =========================

        // [Test]
        // public void Week8_Day4_OrderService_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.OrderService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     Assert.IsNotNull(serviceType, "The OrderService was not found in the assembly.");
        // }

        // [Test]
        // public void Week8_Day4_CartService_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.CartService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     Assert.IsNotNull(serviceType, "The CartService was not found in the assembly.");
        // }

        [Test]
        public void Week8_Day4_OrderService_GetOrderById_Method_Exists()
        {
            string assemblyName = "dotnetapp2";
            string typeName = "dotnetapp2.Services.OrderService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            MethodInfo methodInfo = serviceType.GetMethod("GetOrderById");
            Assert.IsNotNull(methodInfo, "The GetOrderById method was not found in the OrderService.");
        }

        [Test]
        public void Week8_Day4_OrderService_GetAllOrders_Method_Exists()
        {
            string assemblyName = "dotnetapp2";
            string typeName = "dotnetapp2.Services.OrderService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            MethodInfo methodInfo = serviceType.GetMethod("GetAllOrders");
            Assert.IsNotNull(methodInfo, "The GetAllOrders method was not found in the OrderService.");
        }

        [Test]
        public void Week8_Day4_OrderService_GetOrdersByUserId_Method_Exists()
        {
            string assemblyName = "dotnetapp2";
            string typeName = "dotnetapp2.Services.OrderService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            MethodInfo methodInfo = serviceType.GetMethod("GetOrdersByUserId");
            Assert.IsNotNull(methodInfo, "The GetOrdersByUserId method was not found in the OrderService.");
        }

        // [Test]
        // public void Week8_Day4_OrderService_UpdateOrderStatus_Method_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.OrderService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     MethodInfo methodInfo = serviceType.GetMethod("UpdateOrderStatus");
        //     Assert.IsNotNull(methodInfo, "The UpdateOrderStatus method was not found in the OrderService.");
        // }

        // [Test]
        // public void Week8_Day4_OrderService_GetOrderItems_Method_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.OrderService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     MethodInfo methodInfo = serviceType.GetMethod("GetOrderItems");
        //     Assert.IsNotNull(methodInfo, "The GetOrderItems method was not found in the OrderService.");
        // }

        // ========================= CART SERVICE METHODS TESTS =========================

        // [Test]
        // public void Week8_Day4_CartService_GetOrCreateCart_Method_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.CartService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     MethodInfo methodInfo = serviceType.GetMethod("GetOrCreateCart");
        //     Assert.IsNotNull(methodInfo, "The GetOrCreateCart method was not found in the CartService.");
        // }

        [Test]
        public void Week8_Day4_CartService_AddItemToCart_Method_Exists()
        {
            string assemblyName = "dotnetapp2";
            string typeName = "dotnetapp2.Services.CartService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            MethodInfo methodInfo = serviceType.GetMethod("AddItemToCart");
            Assert.IsNotNull(methodInfo, "The AddItemToCart method was not found in the CartService.");
        }

        [Test]
        public void Week8_Day4_CartService_RemoveItemFromCart_Method_Exists()
        {
            string assemblyName = "dotnetapp2";
            string typeName = "dotnetapp2.Services.CartService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            MethodInfo methodInfo = serviceType.GetMethod("RemoveItemFromCart");
            Assert.IsNotNull(methodInfo, "The RemoveItemFromCart method was not found in the CartService.");
        }

        // [Test]
        // public void Week8_Day4_CartService_UpdateItemQuantity_Method_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.CartService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     MethodInfo methodInfo = serviceType.GetMethod("UpdateItemQuantity");
        //     Assert.IsNotNull(methodInfo, "The UpdateItemQuantity method was not found in the CartService.");
        // }

        // [Test]
        // public void Week8_Day4_CartService_ClearCart_Method_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.CartService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     MethodInfo methodInfo = serviceType.GetMethod("ClearCart");
        //     Assert.IsNotNull(methodInfo, "The ClearCart method was not found in the CartService.");
        // }

        [Test]
        public void Week8_Day4_CartService_GetCartByUserId_Method_Exists()
        {
            string assemblyName = "dotnetapp2";
            string typeName = "dotnetapp2.Services.CartService";
            Assembly assembly = Assembly.Load(assemblyName);
            Type serviceType = assembly.GetType(typeName);
            MethodInfo methodInfo = serviceType.GetMethod("GetCartByUserId");
            Assert.IsNotNull(methodInfo, "The GetCartByUserId method was not found in the CartService.");
        }

        // [Test]
        // public void Week8_Day4_CartService_GetCartWithItems_Method_Exists()
        // {
        //     string assemblyName = "dotnetapp2";
        //     string typeName = "dotnetapp2.Services.CartService";
        //     Assembly assembly = Assembly.Load(assemblyName);
        //     Type serviceType = assembly.GetType(typeName);
        //     MethodInfo methodInfo = serviceType.GetMethod("GetCartWithItems");
        //     Assert.IsNotNull(methodInfo, "The GetCartWithItems method was not found in the CartService.");
        // }
    }
}
