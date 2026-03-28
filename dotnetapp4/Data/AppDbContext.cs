using Microsoft.EntityFrameworkCore;
using CommonLibrary.Models;

namespace dotnetapp4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

         
    }
}
