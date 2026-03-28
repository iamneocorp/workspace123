using dotnetapp2.Data;
using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _context;

        public OrderItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public OrderItem FindById(long id)
        {
            return _context.OrderItems.Find(id);
        }

        public List<OrderItem> FindByOrderId(long orderId)
        {
            return _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToList();
        }

        public OrderItem Save(OrderItem orderItem)
        {
            if (orderItem.Id == 0)
            {
                _context.OrderItems.Add(orderItem);
            }
            else
            {
                _context.OrderItems.Update(orderItem);
            }
            _context.SaveChanges();
            return orderItem;
        }

        public void Delete(OrderItem orderItem)
        {
            _context.OrderItems.Remove(orderItem);
            _context.SaveChanges();
        }
    }
}
