using CommonLibrary.Models;

namespace dotnetapp3.Repositories
{
    public interface IPaymentRepository
    {
        Payment FindById(long id);
        List<Payment> FindByUserId(long userId);
        List<Payment> FindByOrderId(long orderId);
        Payment Save(Payment payment);
        void Delete(Payment payment);
    }
}
