using CommonLibrary.Models;

namespace dotnetapp3.Services
{
    public interface IPaymentService
    {
        Task<Payment> ProcessPayment(Payment payment, string token);
        Payment ProcessPayment(Payment payment);
        Payment GetPaymentById(long id);
        List<Payment> GetPaymentsByUserId(long userId);
        List<Payment> GetPaymentsByOrderId(long orderId);
    }
}
