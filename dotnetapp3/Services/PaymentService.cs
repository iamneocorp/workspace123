using CommonLibrary.Models;
using dotnetapp3.Repositories;

namespace dotnetapp3.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IOrderClientService _orderClientService;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IOrderClientService orderClientService)
        {
            _paymentRepository = paymentRepository;
            _orderClientService = orderClientService;
        }

        // ===================== PROCESS PAYMENT =====================
        public async Task<Payment> ProcessPayment(Payment payment, string token)
        {
            payment.TransactionReference = Guid.NewGuid().ToString();
            payment.CreatedAt = DateTime.UtcNow;
            payment.UpdatedAt = DateTime.UtcNow;

            if (payment.PaymentMethod == PaymentMethod.CASH_ON_DELIVERY)
            {
                payment.Status = PaymentStatus.PENDING;
                payment = _paymentRepository.Save(payment);

                if (payment.OrderId > 0)
                {
                    await _orderClientService.UpdateOrderStatus(
                        payment.OrderId, "CONFIRMED", token);
                }
            }
            else
            {
                payment.Status = PaymentStatus.COMPLETED;
                payment = _paymentRepository.Save(payment);

                if (payment.OrderId > 0)
                {
                    var updated = await _orderClientService.UpdateOrderStatus(
                        payment.OrderId, "CONFIRMED", token);

                    if (!updated)
                    {
                        Console.WriteLine(
                            $"Warning: Failed to update order status for order {payment.OrderId}");
                    }
                }
            }

            return payment;
        }

        public Payment ProcessPayment(Payment payment)
        {
            return ProcessPayment(payment, null).GetAwaiter().GetResult();
        }

        public Payment GetPaymentById(long id)
        {
            return _paymentRepository.FindById(id);
        }

        public List<Payment> GetPaymentsByUserId(long userId)
        {
            return _paymentRepository.FindByUserId(userId);
        }

        public List<Payment> GetPaymentsByOrderId(long orderId)
        {
            return _paymentRepository.FindByOrderId(orderId);
        }
    }
}
