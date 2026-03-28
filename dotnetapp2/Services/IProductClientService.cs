namespace dotnetapp2.Services
{
    public interface IProductClientService
    {
        Task<bool> CheckInventory(long productId, int quantity);
        Task<bool> ReduceInventory(long productId, int quantity, string token);
        Task<Dictionary<string, object>> GetProduct(long productId);
        Task<long?> GetSellerId(long productId);
    }
}
