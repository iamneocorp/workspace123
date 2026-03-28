using dotnetapp3.Data;
using CommonLibrary.Models;

namespace dotnetapp3.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public Payment FindById(long id)
        {
            return _context.Payments.Find(id);
        }

        public List<Payment> FindByUserId(long userId)
        {
            return _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
        }

        public List<Payment> FindByOrderId(long orderId)
        {
            return _context.Payments
                .Where(p => p.OrderId == orderId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
        }

        public Payment Save(Payment payment)
        {
            if (payment.Id == 0)
            {
                _context.Payments.Add(payment);
            }
            else
            {
                _context.Payments.Update(payment);
            }
            _context.SaveChanges();
            return payment;
        }

        public void Delete(Payment payment)
        {
            _context.Payments.Remove(payment);
            _context.SaveChanges();
        }
    }
}
