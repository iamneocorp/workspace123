using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace dotnetapp2.Services
{
    public class ProductClientService : IProductClientService
    {
        private readonly HttpClient _httpClient;

        private const string PRODUCT_SERVICE_URL = "https://8080-baaeebabdbae337686939aababaebabetwo.premiumproject.examly.io";

        public ProductClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ====================== CHECK INVENTORY ======================

        public async Task<bool> CheckInventory(long productId, int quantity)
        {
            try
            {
                return true;
                var response = await _httpClient.GetAsync(
                    $"{PRODUCT_SERVICE_URL}/api/products/{productId}/inventory");

                if (!response.IsSuccessStatusCode)
                    return false;

                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

                if (data != null && data.ContainsKey("stockQuantity"))
                {
                    var stock = Convert.ToInt32(data["stockQuantity"]);
                    return stock >= quantity;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking inventory for product {productId}: {ex.Message}");
                return false;
            }
        }

        // ====================== REDUCE INVENTORY ======================

        public async Task<bool> ReduceInventory(long productId, int quantity, string token)
        {
            try
            {
                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{PRODUCT_SERVICE_URL}/api/products/{productId}/reduce-inventory");

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                var body = new Dictionary<string, int>
                {
                    ["quantity"] = quantity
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
                Console.WriteLine($"Error reducing inventory for product {productId}: {ex.Message}");
                return false;
            }
        }

        // ====================== GET PRODUCT ======================

        public async Task<Dictionary<string, object>> GetProduct(long productId)
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"{PRODUCT_SERVICE_URL}/api/product/{productId}");

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting product {productId}: {ex.Message}");
                return null;
            }
        }

        // ====================== GET SELLER ID ======================

        // public async Task<long?> GetSellerId(long productId)
        // {
        //     try
        //     {
        //         Console.WriteLine("product12Id" + productId);
        //         var product = await GetProduct(productId);
        //         Console.WriteLine("product" + product);
        //         if (product != null && product.ContainsKey("sellerId"))
        //         {
        //             var sellerObj = product["sellerId"];
        //             Console.WriteLine("sellerObj "+ Convert.ToInt64(sellerObj));
        //             return Convert.ToInt64(sellerObj);
        //         }
        //         return null;
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"Error getting seller ID for product {productId}: {ex.Message}");
        //         return null;
        //     }
        // }

        public async Task<long?> GetSellerId(long productId)
        {
            try
            {
                var product = await GetProduct(productId);

                if (product != null && product.TryGetValue("sellerId", out var sellerObj))
                {
                    if (sellerObj is JsonElement element &&
                        element.ValueKind == JsonValueKind.Number &&
                        element.TryGetInt64(out long sellerId))
                    {
                        return sellerId;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting seller ID for product {productId}: {ex.Message}");
                return null;
            }
        }

    }
}
