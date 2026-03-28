using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public interface ICartItemRepository
    {
        CartItem FindById(long id);
        CartItem FindByCartIdAndProductId(long cartId, long productId);
        List<CartItem> FindByCartId(long cartId);
        CartItem Save(CartItem cartItem);
        void Delete(CartItem cartItem);
        void DeleteByCartId(long cartId);
    }
}
