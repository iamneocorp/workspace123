using dotnetapp2.Data;
using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public Cart FindById(long id)
        {
            return _context.Carts.Find(id);
        }

        public Cart FindByUserId(long userId)
        {
            return _context.Carts.FirstOrDefault(c => c.UserId == userId);
        }

        public Cart Save(Cart cart)
        {
            if (cart.Id == 0)
            {
                _context.Carts.Add(cart);
            }
            else
            {
                _context.Carts.Update(cart);
            }
            _context.SaveChanges();
            return cart;
        }

        public void Delete(Cart cart)
        {
            _context.Carts.Remove(cart);
            _context.SaveChanges();
        }
    }
}
