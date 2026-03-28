using CommonLibrary.Models;

namespace dotnetapp2.Services
{
    public interface ICartService
    {
        Cart GetOrCreateCart(long userId);
        Cart AddItemToCart(long userId, long productId, int quantity, decimal price);
        Cart RemoveItemFromCart(long userId, long productId);
        Cart UpdateItemQuantity(long userId, long productId, int quantity);
        void ClearCart(long userId);
        Cart GetCartByUserId(long userId);
        object GetCartWithItems(long cartId);
    }
}
