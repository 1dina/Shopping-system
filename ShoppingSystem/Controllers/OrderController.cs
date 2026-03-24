using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ShoppingEntities.Repositories;
using ShoppingEntities.Repositories.ShoppingRepositories.Repositories;

namespace ShoppingSystem.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IProductRepository _productRepository;
        private readonly IRepository<ShoppingEntities.Entities.AppUser> _userRepository;

        public OrderController(
            IOrderRepository orderRepository,
            IAddressRepository addressRepository,
            IProductRepository productRepository,
            IRepository<ShoppingEntities.Entities.AppUser> userRepository)
        {
            _orderRepository = orderRepository;
            _addressRepository = addressRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var orders = await _orderRepository.GetOrdersByUserAsync(userId);
                return View(orders);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Login", "Account");
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var order = await _orderRepository.GetOrderWithItemsAsync(id);
                if (order == null)
                {
                    return NotFound();
                }

                if (order.UserId != userId)
                {
                    return Unauthorized();
                }

                var items = await _orderRepository.GetOrderItemsByOrderAsync(id);
                ViewBag.Items = items.ToList();
                ViewBag.Address = order.Address;
                return View(order);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var cartJson = HttpContext.Session.GetString("cart");
                var cart = string.IsNullOrEmpty(cartJson)
                    ? new Dictionary<int, int>()
                    : JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson) ?? new Dictionary<int, int>();

                if (cart.Count == 0)
                {
                    TempData["Message"] = "Your cart is empty. Add items before checkout.";
                    return RedirectToAction("Index", "Cart");
                }

                var addresses = await _addressRepository.GetAddressesByUserAsync(userId);
                ViewBag.Addresses = addresses;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error loading checkout: {ex.Message}";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(int? addressId, string street, string city, string country, string zip)
        {

            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var cartJson = HttpContext.Session.GetString("cart");
                var cart = string.IsNullOrEmpty(cartJson)
                    ? new Dictionary<int, int>()
                    : JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson) ?? new Dictionary<int, int>();

                if (cart.Count == 0)
                {
                    TempData["Message"] = "Your cart is empty.";
                    return RedirectToAction("Index", "Cart");
                }

                int shippingAddressId;

                if (addressId.HasValue && addressId.Value > 0)
                {
                    shippingAddressId = addressId.Value;
                }
                else if (!string.IsNullOrEmpty(street) && !string.IsNullOrEmpty(city))
                {
                    var newAddress = new ShoppingEntities.Entities.Address
                    {
                        Street = street,
                        City = city,
                        Country = country,
                        Zip = zip,
                        UserId = userId
                    };

                    await _addressRepository.AddAsync(newAddress);
                    await _addressRepository.SaveAsync();
                    shippingAddressId = newAddress.AddressId;
                }
                else
                {
                    TempData["Message"] = "Please select or enter a shipping address.";
                    return RedirectToAction("Create");
                }

                decimal totalAmount = 0;
                var cartProducts = new List<(int ProductId, int Quantity, decimal UnitPrice)>();
                foreach (var cartItem in cart)
                {
                    var product = await _productRepository.GetByIdAsync(cartItem.Key);
                    if (product == null)
                    {
                        TempData["Message"] = $"Product not found";
                        return RedirectToAction("Create");
                    }
                    if (product.StockQuantity < cartItem.Value)
                    {
                        TempData["Message"] = $"Insufficient stock for {product.Name}. Available: {product.StockQuantity}, Requested: {cartItem.Value}";
                        return RedirectToAction("Create");
                    }

                    decimal lineTotal = product.Price * cartItem.Value;
                    totalAmount += lineTotal;
                    cartProducts.Add((cartItem.Key, cartItem.Value, product.Price));
                }

                decimal tax = totalAmount * 0.1m;
                totalAmount += tax;

                var order = new ShoppingEntities.Entities.Order
                {
                    OrderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}",
                    UserId = userId,
                    ShippingAddressId = shippingAddressId,
                    OrderDate = DateTime.Now,
                    Status = 0, //Pending
                    TotalAmount = totalAmount
                };

                await _orderRepository.AddAsync(order);
                await _orderRepository.SaveAsync();

                foreach (var (productId, quantity, unitPrice) in cartProducts)
                {
                    var product = await _productRepository.GetByIdAsync(productId);
                    int previousStock = product.StockQuantity;
                    product.StockQuantity -= quantity;
                    await _productRepository.UpdateAsync(product);
                    var orderItem = new ShoppingEntities.Entities.OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = productId,
                        UnitPrice = unitPrice,
                        Quantity = quantity,
                        LineTotal = unitPrice * quantity
                    };

                    await _orderRepository.AddOrderItemAsync(orderItem);
                }

                await _orderRepository.SaveAsync();
                await _productRepository.SaveAsync();

                HttpContext.Session.Remove("cart");
                TempData["SuccessMessage"] = $"Order {order.OrderNumber} placed successfully!";

                return RedirectToAction("Details", new { id = order.OrderId });
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error creating order: {ex.Message}";
                return RedirectToAction("Create");
            }
        }
    }
}