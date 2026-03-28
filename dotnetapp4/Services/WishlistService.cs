using dotnetapp4.Data;
using CommonLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnetapp4.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly AppDbContext _context;

        public WishlistService(AppDbContext context)
        {
            _context = context;
        }

        public Wishlist AddToWishlist(long userId, long productId)
        {
            // Check if already in wishlist
            var existing = _context.Wishlists
                .FirstOrDefault(w => w.UserId == userId && w.ProductId == productId);

            if (existing != null)
            {
                throw new InvalidOperationException("Product already in wishlist");
            }

            // Validate user and product exist
            var userExists = _context.Users.Any(u => u.Id == userId);
            var productExists = _context.Products.Any(p => p.Id == productId);

            if (!userExists)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found");
            }

            if (!productExists)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found");
            }

            var wishlist = new Wishlist
            {
                UserId = userId,
                ProductId = productId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Wishlists.Add(wishlist);
            _context.SaveChanges();

            return wishlist;
        }

        public IEnumerable<Wishlist> GetWishlistByUserId(long userId)
        {
            return _context.Wishlists
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.CreatedAt)
                .ToList();
        }

        public bool IsProductInWishlist(long userId, long productId)
        {
            return _context.Wishlists
                .Any(w => w.UserId == userId && w.ProductId == productId);
        }

        public void RemoveFromWishlist(long userId, long productId)
        {
            var wishlist = _context.Wishlists
                .FirstOrDefault(w => w.UserId == userId && w.ProductId == productId);

            if (wishlist != null)
            {
                _context.Wishlists.Remove(wishlist);
                _context.SaveChanges();
            }
        }

        public void ClearWishlist(long userId)
        {
            var wishlists = _context.Wishlists
                .Where(w => w.UserId == userId)
                .ToList();

            _context.Wishlists.RemoveRange(wishlists);
            _context.SaveChanges();
        }
    }
}
