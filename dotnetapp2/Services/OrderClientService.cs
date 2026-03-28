using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace dotnetapp2.Services
{
    public class OrderClientService : IOrderClientService
    {
        private readonly HttpClient _httpClient;

        private const string ORDER_SERVICE_URL = "http://ecommerce-order-service";

        public OrderClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ===================== UPDATE ORDER STATUS =====================
        public async Task<bool> UpdateOrderStatus(long orderId, string status, string token)
        {
            try
            {
                var request = new HttpRequestMessage(
                    HttpMethod.Put,
                    $"{ORDER_SERVICE_URL}/api/orders/{orderId}/status");

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                var body = new Dictionary<string, string>
                {
                    ["status"] = status
                };

                request.Content = new StringContent(
                    JsonSerializer.Serialize(body),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.SendAsync(request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error updating order status for order {orderId}: {ex.Message}");
                return false;
            }
        }
    }
}
