namespace dotnetapp3.Services
{
    public interface IOrderClientService
    {
        Task<bool> UpdateOrderStatus(long orderId, string status, string token);
    }
}
