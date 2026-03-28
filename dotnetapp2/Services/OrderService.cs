using dotnetapp2.DTOs;
using CommonLibrary.Models;
using dotnetapp2.Repositories;

namespace dotnetapp2.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IOrderWebSocketService _webSocketService;
        private readonly IProductClientService _productClientService;

        public OrderService(
            IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            IOrderWebSocketService webSocketService,
            IProductClientService productClientService)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _webSocketService = webSocketService;
            _productClientService = productClientService;
        }

        // public async Task<Order> CreateOrder(
        //     Order order,
        //     List<Dictionary<string, object>> items,
        //     string token)
        // {
        //     // Validate inventory
        //     if (items != null)
        //     {
        //         foreach (var item in items)
        //         {
        //             var productId = Convert.ToInt64(item["productId"]);
        //             var quantity = Convert.ToInt32(item["quantity"]);

        //             var hasInventory = await _productClientService.CheckInventory(productId, quantity);
        //             if (!hasInventory)
        //             {
        //                 throw new Exception(
        //                     $"Insufficient inventory for product ID: {productId}");
        //             }
        //         }
        //     }

        //     order.CreatedAt = DateTime.UtcNow;
        //     order.UpdatedAt = DateTime.UtcNow;
        //     order.Status = OrderStatus.PENDING;

        //     var saved = _orderRepository.Save(order);

        //     var sellerIds = new HashSet<long>();

        //     if (items != null)
        //     {
        //         foreach (var item in items)
        //         {
        //             var productId = Convert.ToInt64(item["productId"]);
        //             var quantity = Convert.ToInt32(item["quantity"]);
        //             var price = Convert.ToDecimal(item["price"]);

        //             var product = await _productClientService.GetProduct(productId);
        //             var productName =
        //                 product != null && product.ContainsKey("name")
        //                     ? product["name"].ToString()
        //                     : "Product";

        //             var sellerId = await _productClientService.GetSellerId(productId);
        //             if (sellerId.HasValue)
        //                 sellerIds.Add(sellerId.Value);

        //             var orderItem = new OrderItem
        //             {
        //                 OrderId = saved.Id,
        //                 ProductId = productId,
        //                 ProductName = productName,
        //                 Quantity = quantity,
        //                 Price = price,
        //                 Subtotal = price * quantity,
        //                 CreatedAt = DateTime.UtcNow
        //             };

        //             _orderItemRepository.Save(orderItem);

        //             var inventoryReduced =
        //                 await _productClientService.ReduceInventory(
        //                     productId, quantity, token);

        //             if (!inventoryReduced)
        //             {
        //                 Console.WriteLine(
        //                     $"Warning: Failed to reduce inventory for product {productId}");
        //             }
        //         }
        //     }

        //     _webSocketService.SendOrderUpdateToCustomer(
        //         order.UserId, saved);

        //     foreach (var sellerId in sellerIds)
        //     {
        //         _webSocketService.SendNewOrderNotificationToSeller(
        //             sellerId, saved);
        //     }

        //     return saved;
        // }

        public async Task<Order> CreateOrder(
            Order order,
            List<OrderItemRequest> items,
            string token)
        {
            // ===================== INVENTORY VALIDATION =====================
            if (items != null && items.Any())
            {
                foreach (var item in items)
                {
                    var hasInventory = await _productClientService
                        .CheckInventory(item.ProductId, item.Quantity);

                    if (!hasInventory)
                    {
                        throw new Exception(
                            $"Insufficient inventory for product ID: {item.ProductId}");
                    }
                }
            }

            // ===================== ORDER CREATION =====================
            order.CreatedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;
            order.Status = OrderStatus.PENDING;

            var saved = _orderRepository.Save(order);

            var sellerIds = new HashSet<long>();

            // ===================== ORDER ITEMS =====================
            if (items != null && items.Any())
            {
                foreach (var item in items)
                {
                    var product = await _productClientService.GetProduct(item.ProductId);

                    var productName =
                        product != null && product.ContainsKey("name")
                            ? product["name"].ToString()
                            : "Product";

                    var sellerId =
                        await _productClientService.GetSellerId(item.ProductId);

                    if (sellerId.HasValue)
                        sellerIds.Add(sellerId.Value);

                    var orderItem = new OrderItem
                    {
                        OrderId = saved.Id,
                        ProductId = item.ProductId,
                        ProductName = productName,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Subtotal = item.Price * item.Quantity,
                        CreatedAt = DateTime.UtcNow
                    };

                    _orderItemRepository.Save(orderItem);

                    var inventoryReduced =
                        await _productClientService.ReduceInventory(
                            item.ProductId,
                            item.Quantity,
                            token);

                    if (!inventoryReduced)
                    {
                        Console.WriteLine(
                            $"Warning: Failed to reduce inventory for product {item.ProductId}");
                    }
                }
            }

            // ===================== NOTIFICATIONS =====================
            _webSocketService.SendOrderUpdateToCustomer(
                order.UserId, saved);

            foreach (var sellerId in sellerIds)
            {
                _webSocketService.SendNewOrderNotificationToSeller(
                    sellerId, saved);
            }

            return saved;
        }


        public Order CreateOrder(Order order, List<OrderItemRequest> items)
            => CreateOrder(order, items, null).GetAwaiter().GetResult();

        public Order CreateOrder(Order order)
            => CreateOrder(order, null, null).GetAwaiter().GetResult();

        public Order GetOrderById(long id)
        {
            return _orderRepository.FindById(id);
        }

        public List<OrderItem> GetOrderItems(long orderId)
        {
            return _orderItemRepository.FindByOrderId(orderId);
        }

        public List<Order> GetAllOrders()
        {
            return _orderRepository.FindAll();
        }

        public List<Order> GetOrdersByUserId(long userId)
        {
            return _orderRepository.FindByUserId(userId);
        }

        public async Task<List<Order>> GetOrdersBySellerId(long sellerId)
        {
            var allOrders = _orderRepository.FindAll();
            var sellerOrders = new List<Order>();

            foreach (var order in allOrders)
            {
                var orderItems = GetOrderItems(order.Id);
                Console.WriteLine("OrdetIt "+ orderItems);
                
                foreach (var item in orderItems)
                {
                    var productSellerId = await _productClientService.GetSellerId(item.ProductId);
                    Console.WriteLine("idddd "+ productSellerId);
                    if (productSellerId.HasValue && productSellerId.Value == sellerId)
                    {
                        sellerOrders.Add(order);
                        break; // Order already added, move to next order
                    }
                }
            }

            return sellerOrders;
        }

        public async Task<Order> UpdateOrderStatus(long id, OrderStatus status)
        {
            var order = _orderRepository.FindById(id)
                ?? throw new Exception("Order not found");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            var updated = _orderRepository.Save(order);

            var orderItems = GetOrderItems(id);
            var sellerIds = new HashSet<long>();

            foreach (var item in orderItems)
            {
                var sellerId = await _productClientService.GetSellerId(item.ProductId);
                if (sellerId.HasValue)
                    sellerIds.Add(sellerId.Value);
            }

            await _webSocketService.SendOrderStatusUpdate(
                order.UserId, id, status);

            foreach (var sellerId in sellerIds)
            {
                await _webSocketService.SendOrderStatusUpdateToSeller(
                    sellerId, id, status);
            }

            return updated;
        }
    }
}
