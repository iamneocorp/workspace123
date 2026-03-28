using Microsoft.EntityFrameworkCore;
using CommonLibrary.Models;

namespace dotnetapp3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}
