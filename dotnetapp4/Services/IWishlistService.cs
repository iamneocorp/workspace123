using CommonLibrary.Models;

namespace dotnetapp4.Services
{
    public interface IWishlistService
    {
        Wishlist AddToWishlist(long userId, long productId);
        IEnumerable<Wishlist> GetWishlistByUserId(long userId);
        bool IsProductInWishlist(long userId, long productId);
        void RemoveFromWishlist(long userId, long productId);
        void ClearWishlist(long userId);
    }
}
