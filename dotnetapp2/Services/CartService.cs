using CommonLibrary.Models;
using dotnetapp2.Repositories;

namespace dotnetapp2.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IOrderWebSocketService _webSocketService;

        public CartService(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IOrderWebSocketService webSocketService)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _webSocketService = webSocketService;
        }

        public Cart GetOrCreateCart(long userId)
        {
            var cart = _cartRepository.FindByUserId(userId);
            if (cart != null)
                return cart;

            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            return _cartRepository.Save(cart);
        }

        public Cart AddItemToCart(long userId, long productId, int quantity, decimal price)
        {
            var cart = GetOrCreateCart(userId);

            var existingItem =
                _cartItemRepository.FindByCartIdAndProductId(cart.Id, productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.Price = price;
                existingItem.UpdatedAt = DateTime.UtcNow;
                _cartItemRepository.Save(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    Price = price,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _cartItemRepository.Save(newItem);
            }

            UpdateCartTotal(cart);

            _webSocketService.SendCartUpdate(
                userId,
                GetCartWithItems(cart.Id));

            return cart;
        }

        public Cart RemoveItemFromCart(long userId, long productId)
        {
            var cart = GetOrCreateCart(userId);
            var item =
                _cartItemRepository.FindByCartIdAndProductId(cart.Id, productId);

            if (item != null)
            {
                _cartItemRepository.Delete(item);
                UpdateCartTotal(cart);

                _webSocketService.SendCartUpdate(
                    userId,
                    GetCartWithItems(cart.Id));
            }

            return cart;
        }

        public Cart UpdateItemQuantity(long userId, long productId, int quantity)
        {
            var cart = GetOrCreateCart(userId);
            var item =
                _cartItemRepository.FindByCartIdAndProductId(cart.Id, productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    _cartItemRepository.Delete(item);
                }
                else
                {
                    item.Quantity = quantity;
                    item.UpdatedAt = DateTime.UtcNow;
                    _cartItemRepository.Save(item);
                }

                UpdateCartTotal(cart);

                _webSocketService.SendCartUpdate(
                    userId,
                    GetCartWithItems(cart.Id));
            }

            return cart;
        }

        public void ClearCart(long userId)
        {
            var cart = _cartRepository.FindByUserId(userId);
            if (cart == null) return;

            _cartItemRepository.DeleteByCartId(cart.Id);
            cart.TotalAmount = 0m;
            cart.UpdatedAt = DateTime.UtcNow;
            _cartRepository.Save(cart);

            _webSocketService.SendCartUpdate(
                userId,
                GetCartWithItems(cart.Id));
        }

        public Cart GetCartByUserId(long userId)
        {
            return GetOrCreateCart(userId);
        }

        private void UpdateCartTotal(Cart cart)
        {
            var items = _cartItemRepository.FindByCartId(cart.Id);

            var total = items
                .Select(i => i.Price * i.Quantity)
                .Aggregate(0m, (sum, val) => sum + val);

            cart.TotalAmount = total;
            cart.UpdatedAt = DateTime.UtcNow;
            _cartRepository.Save(cart);
        }

        public object GetCartWithItems(long cartId)
        {
            var cart = _cartRepository.FindById(cartId);
            if (cart == null) return null;

            var items = _cartItemRepository.FindByCartId(cartId);

            return new Dictionary<string, object>
            {
                ["id"] = cart.Id,
                ["userId"] = cart.UserId,
                ["totalAmount"] = cart.TotalAmount,
                ["items"] = items
            };
        }
    }
}
