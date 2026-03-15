using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ShoppingEntities.Repositories;
using ShoppingEntities.Repositories.ShoppingRepositories.Repositories;

namespace ShoppingSystem.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _productRepository;

        public CartController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        private Dictionary<int, int> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString("cart");
            if (string.IsNullOrEmpty(cartJson))
                return new Dictionary<int, int>();

            return JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson) ?? new Dictionary<int, int>();
        }
        private void SaveCartToSession(Dictionary<int, int> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("cart", cartJson);
        }

        public async Task<IActionResult> Index()
        {
            var cart = GetCartFromSession();
            var cartItems = new List<dynamic>();

            foreach (var item in cart)
            {
                var product = await _productRepository.GetByIdAsync(item.Key);
                if (product != null)
                {
                    cartItems.Add(new
                    {
                        ProductId = product.ProductId,
                        ProductName = product.Name,
                        UnitPrice = product.Price,
                        Quantity = item.Value,
                        LineTotal = product.Price * item.Value,
                        StockQuantity = product.StockQuantity
                    });
                }
            }

            ViewBag.CartItems = cartItems;
            ViewBag.Subtotal = cartItems.Sum(x => (decimal)x.LineTotal);
            ViewBag.Tax = ViewBag.Subtotal * 0.1m;
            ViewBag.Shipping = ViewBag.Subtotal > 100 ? 0 : 10m;
            ViewBag.Total = ViewBag.Subtotal + ViewBag.Tax + ViewBag.Shipping;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || product.StockQuantity <= 0)
                return RedirectToAction("Index", "Product");

            var cart = GetCartFromSession();

            if (cart.ContainsKey(productId))
            {
                if (cart[productId] + quantity > product.StockQuantity)
                    cart[productId] = product.StockQuantity;
                else
                    cart[productId] += quantity;
            }
            else
            {
                cart[productId] = quantity > product.StockQuantity ? product.StockQuantity : quantity;
            }

            SaveCartToSession(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCartFromSession();
            cart.Remove(productId);
            SaveCartToSession(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(Dictionary<int, int> quantities)
        {
            var cart = GetCartFromSession();

            foreach (var item in quantities)
            {
                if (item.Value <= 0)
                {
                    cart.Remove(item.Key);
                }
                else
                {
                    var product = await _productRepository.GetByIdAsync(item.Key);
                    if (product != null && item.Value <= product.StockQuantity)
                    {
                        cart[item.Key] = item.Value;
                    }
                }
            }

            SaveCartToSession(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("cart");
            return RedirectToAction("Index");
        }
    }
}
