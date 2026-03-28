using dotnetapp2.Data;
using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _context;

        public CartItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public CartItem FindById(long id)
        {
            return _context.CartItems.Find(id);
        }

        public CartItem FindByCartIdAndProductId(long cartId, long productId)
        {
            return _context.CartItems
                .FirstOrDefault(ci => ci.CartId == cartId && ci.ProductId == productId);
        }

        public List<CartItem> FindByCartId(long cartId)
        {
            return _context.CartItems
                .Where(ci => ci.CartId == cartId)
                .ToList();
        }

        public CartItem Save(CartItem cartItem)
        {
            if (cartItem.Id == 0)
            {
                _context.CartItems.Add(cartItem);
            }
            else
            {
                _context.CartItems.Update(cartItem);
            }
            _context.SaveChanges();
            return cartItem;
        }

        public void Delete(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
            _context.SaveChanges();
        }

        public void DeleteByCartId(long cartId)
        {
            var items = _context.CartItems.Where(ci => ci.CartId == cartId).ToList();
            _context.CartItems.RemoveRange(items);
            _context.SaveChanges();
        }
    }
}
