using dotnetapp2.Data;
using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public Order FindById(long id)
        {
            return _context.Orders.Find(id);
        }

        public List<Order> FindAll()
        {
            return _context.Orders.OrderByDescending(o => o.CreatedAt).ToList();
        }

        public List<Order> FindByUserId(long userId)
        {
            return _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }

        public Order Save(Order order)
        {
            if (order.Id == 0)
            {
                _context.Orders.Add(order);
            }
            else
            {
                _context.Orders.Update(order);
            }
            _context.SaveChanges();
            return order;
        }

        public void Delete(Order order)
        {
            _context.Orders.Remove(order);
            _context.SaveChanges();
        }
    }
}
