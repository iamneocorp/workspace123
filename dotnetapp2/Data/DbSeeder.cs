// using dotnetapp2.Data;
// using CommonLibrary.Models;
// using Microsoft.EntityFrameworkCore;

// namespace dotnetapp2.Data
// {
//     public static class DbSeeder
//     {
//         public static async Task SeedAsync(AppDbContext context)
//         {
//             // Ensure database is created
//             await context.Database.EnsureCreatedAsync();

//             // Check if data already exists
//             if (await context.Categories.AnyAsync())
//             {
//                 return; // Database has been seeded
//             }

//             // Seed Categories
//             var categories = new List<Category>
//             {
//                 new Category
//                 {
//                     Name = "Electronics",
//                     Description = "Electronic devices, gadgets, and accessories",
//                     ImageUrl = "https://example.com/images/electronics.jpg",
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Category
//                 {
//                     Name = "Clothing",
//                     Description = "Fashion and apparel for men, women, and children",
//                     ImageUrl = "https://example.com/images/clothing.jpg",
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Category
//                 {
//                     Name = "Books",
//                     Description = "Physical and digital books across all genres",
//                     ImageUrl = "https://example.com/images/books.jpg",
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Category
//                 {
//                     Name = "Home & Kitchen",
//                     Description = "Home appliances, furniture, and kitchen essentials",
//                     ImageUrl = "https://example.com/images/home-kitchen.jpg",
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Category
//                 {
//                     Name = "Sports & Outdoors",
//                     Description = "Sports equipment, outdoor gear, and fitness accessories",
//                     ImageUrl = "https://example.com/images/sports.jpg",
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 }
//             };

//             await context.Categories.AddRangeAsync(categories);
//             await context.SaveChangesAsync();

//             // Seed Products
//             var products = new List<Product>
//             {
//                 // Electronics
//                 new Product
//                 {
//                     Name = "Premium Laptop",
//                     Description = "High-performance laptop with 16GB RAM and 512GB SSD",
//                     Price = 1299.99m,
//                     DiscountPrice = 1199.99m,
//                     CategoryId = 1,
//                     StockQuantity = 25,
//                     ImageUrl = "https://example.com/images/laptop.jpg",
//                     Rating = 4.5,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Product
//                 {
//                     Name = "Wireless Headphones",
//                     Description = "Noise-cancelling wireless headphones with 30-hour battery life",
//                     Price = 249.99m,
//                     DiscountPrice = 199.99m,
//                     CategoryId = 1,
//                     StockQuantity = 100,
//                     ImageUrl = "https://example.com/images/headphones.jpg",
//                     Rating = 4.7,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Product
//                 {
//                     Name = "Smartphone",
//                     Description = "Latest flagship smartphone with advanced camera system",
//                     Price = 899.99m,
//                     CategoryId = 1,
//                     StockQuantity = 50,
//                     ImageUrl = "https://example.com/images/smartphone.jpg",
//                     Rating = 4.8,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },

//                 // Clothing
//                 new Product
//                 {
//                     Name = "Classic T-Shirt",
//                     Description = "100% cotton comfortable t-shirt available in multiple colors",
//                     Price = 29.99m,
//                     DiscountPrice = 19.99m,
//                     CategoryId = 2,
//                     StockQuantity = 200,
//                     ImageUrl = "https://example.com/images/tshirt.jpg",
//                     Rating = 4.3,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Product
//                 {
//                     Name = "Denim Jeans",
//                     Description = "Premium quality denim jeans with modern fit",
//                     Price = 79.99m,
//                     CategoryId = 2,
//                     StockQuantity = 150,
//                     ImageUrl = "https://example.com/images/jeans.jpg",
//                     Rating = 4.5,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },

//                 // Books
//                 new Product
//                 {
//                     Name = "Programming in C#",
//                     Description = "Comprehensive guide to C# programming and .NET development",
//                     Price = 49.99m,
//                     DiscountPrice = 39.99m,
//                     CategoryId = 3,
//                     StockQuantity = 75,
//                     ImageUrl = "https://example.com/images/csharp-book.jpg",
//                     Rating = 4.6,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Product
//                 {
//                     Name = "Mystery Novel Collection",
//                     Description = "Best-selling mystery novels bundle - 3 books",
//                     Price = 35.99m,
//                     CategoryId = 3,
//                     StockQuantity = 120,
//                     ImageUrl = "https://example.com/images/mystery-books.jpg",
//                     Rating = 4.4,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },

//                 // Home & Kitchen
//                 new Product
//                 {
//                     Name = "Coffee Maker",
//                     Description = "Programmable coffee maker with thermal carafe",
//                     Price = 89.99m,
//                     DiscountPrice = 69.99m,
//                     CategoryId = 4,
//                     StockQuantity = 60,
//                     ImageUrl = "https://example.com/images/coffee-maker.jpg",
//                     Rating = 4.5,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Product
//                 {
//                     Name = "Kitchen Knife Set",
//                     Description = "Professional 8-piece stainless steel knife set with block",
//                     Price = 129.99m,
//                     CategoryId = 4,
//                     StockQuantity = 40,
//                     ImageUrl = "https://example.com/images/knife-set.jpg",
//                     Rating = 4.7,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },

//                 // Sports & Outdoors
//                 new Product
//                 {
//                     Name = "Yoga Mat",
//                     Description = "Eco-friendly non-slip yoga mat with carrying strap",
//                     Price = 34.99m,
//                     DiscountPrice = 24.99m,
//                     CategoryId = 5,
//                     StockQuantity = 180,
//                     ImageUrl = "https://example.com/images/yoga-mat.jpg",
//                     Rating = 4.6,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 },
//                 new Product
//                 {
//                     Name = "Running Shoes",
//                     Description = "Lightweight running shoes with cushioned sole",
//                     Price = 119.99m,
//                     CategoryId = 5,
//                     StockQuantity = 90,
//                     ImageUrl = "https://example.com/images/running-shoes.jpg",
//                     Rating = 4.8,
//                     ReviewCount = 0,
//                     IsActive = true,
//                     CreatedAt = DateTime.UtcNow,
//                     UpdatedAt = DateTime.UtcNow
//                 }
//             };

//             await context.Products.AddRangeAsync(products);
//             await context.SaveChangesAsync();

//             // Seed Reviews
//             var reviews = new List<Review>
//             {
//                 new Review
//                 {
//                     ProductId = 1,
//                     UserId = 101,
//                     Rating = 5,
//                     Comment = "Excellent laptop! Fast and reliable for development work.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-5),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-5)
//                 },
//                 new Review
//                 {
//                     ProductId = 1,
//                     UserId = 102,
//                     Rating = 4,
//                     Comment = "Great performance but a bit pricey.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-3),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-3)
//                 },
//                 new Review
//                 {
//                     ProductId = 2,
//                     UserId = 103,
//                     Rating = 5,
//                     Comment = "Best headphones I've ever owned. Sound quality is amazing!",
//                     CreatedAt = DateTime.UtcNow.AddDays(-7),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-7)
//                 },
//                 new Review
//                 {
//                     ProductId = 2,
//                     UserId = 104,
//                     Rating = 5,
//                     Comment = "Noise cancellation works perfectly. Highly recommended.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-2),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-2)
//                 },
//                 new Review
//                 {
//                     ProductId = 3,
//                     UserId = 105,
//                     Rating = 5,
//                     Comment = "Camera quality is outstanding. Battery life is great too!",
//                     CreatedAt = DateTime.UtcNow.AddDays(-4),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-4)
//                 },
//                 new Review
//                 {
//                     ProductId = 4,
//                     UserId = 106,
//                     Rating = 4,
//                     Comment = "Comfortable and affordable. Good value for money.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-6),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-6)
//                 },
//                 new Review
//                 {
//                     ProductId = 6,
//                     UserId = 107,
//                     Rating = 5,
//                     Comment = "Very informative book for C# beginners. Well explained!",
//                     CreatedAt = DateTime.UtcNow.AddDays(-8),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-8)
//                 },
//                 new Review
//                 {
//                     ProductId = 8,
//                     UserId = 108,
//                     Rating = 4,
//                     Comment = "Makes great coffee. Easy to use and clean.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-1),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-1)
//                 },
//                 new Review
//                 {
//                     ProductId = 10,
//                     UserId = 109,
//                     Rating = 5,
//                     Comment = "Perfect for my daily yoga practice. Non-slip and durable.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-9),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-9)
//                 },
//                 new Review
//                 {
//                     ProductId = 11,
//                     UserId = 110,
//                     Rating = 5,
//                     Comment = "Very comfortable running shoes. Great for long distance runs.",
//                     CreatedAt = DateTime.UtcNow.AddDays(-10),
//                     UpdatedAt = DateTime.UtcNow.AddDays(-10)
//                 }
//             };

//             await context.Reviews.AddRangeAsync(reviews);
//             await context.SaveChangesAsync();

//             // Update product ratings based on reviews
//             var productsWithReviews = await context.Products
//                 .Where(p => context.Reviews.Any(r => r.ProductId == p.Id))
//                 .ToListAsync();

//             foreach (var product in productsWithReviews)
//             {
//                 var productReviews = await context.Reviews
//                     .Where(r => r.ProductId == product.Id)
//                     .ToListAsync();

//                 if (productReviews.Any())
//                 {
//                     product.Rating = Math.Round(productReviews.Average(r => r.Rating), 2);
//                     product.ReviewCount = productReviews.Count;
//                 }
//             }

//             await context.SaveChangesAsync();
//         }
//     }
// }
