using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShoppingEntities.Entities;
using ShoppingEntities.Repositories;
using ShoppingEntities.Repositories.ShoppingRepositories.Repositories;

namespace ShoppingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IOrderRepository _orderRepository;

        public AdminController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _orderRepository = orderRepository;
        }

        public async Task<IActionResult> Products(int page = 1)
        {
            int pageSize = 10;
            var products = await _productRepository.GetAllAsync();
            var pagedProducts = products.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)products.Count() / pageSize);

            return View(pagedProducts);
        }

        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product product)
        {

            try
            {
                if (string.IsNullOrEmpty(product.Name))
                {
                    TempData["Message"] = "Product name is required";
                    return View(product);
                }

                product.CreatedAt = DateTime.Now;
                product.IsActive = true; 
                await _productRepository.AddAsync(product);
                await _productRepository.SaveAsync();
                TempData["SuccessMessage"] = $"Product '{product.Name}' created successfully!";
                return RedirectToAction(nameof(Products));
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error: {ex.Message}";
                return View(product);
            }
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                TempData["Message"] = "Product not found";
                return RedirectToAction(nameof(Products));
            }

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, Product product)
        {
            try
            {
                product.ProductId = id;

                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    TempData["Message"] = "Product not found";
                    return RedirectToAction(nameof(Products));
                }
                existingProduct.Name = product.Name;
                existingProduct.SKU = product.SKU;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.IsActive = product.IsActive;
                await _productRepository.UpdateAsync(existingProduct);
                await _productRepository.SaveAsync();

                var verify = await _productRepository.GetByIdAsync(id);

                TempData["SuccessMessage"] = $"Product '{existingProduct.Name}' updated! IsActive: {verify.IsActive}";
                return RedirectToAction(nameof(Products));
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error: {ex.Message}";
                return View(product);
            }
        }



        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
        public async Task<IActionResult> DeleteProductConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                TempData["Message"] = "⚠️ Product not found or already deleted!";
                return RedirectToAction(nameof(Products));
            }

            try
            {
                string productName = product.Name;
                await _productRepository.DeleteAsync(product.ProductId);
                await _productRepository.SaveAsync();

                TempData["SuccessMessage"] = $"✅ Product '{productName}' deleted successfully!";
            }
            catch (DbUpdateException dbEx)
            {
                var innerMessage = dbEx.InnerException?.Message;

                if (dbEx.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Message"] = "⚠️ Cannot delete this product because it exists in customer orders.";
                }
                else
                {
                    TempData["Message"] = $"Error deleting product: {innerMessage}";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error deleting product: {ex.Message}";
            }

            return RedirectToAction(nameof(Products));
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _categoryRepository.AddAsync(category);
                    await _categoryRepository.SaveAsync();
                    TempData["SuccessMessage"] = "Category created successfully!";
                    return RedirectToAction(nameof(Categories));
                }
                catch (Exception ex)
                {
                    TempData["Message"] = $"Error: {ex.Message}";
                }
            }
            return View(category);
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(int id, Category category)
        {

            category.CategoryId = id;

            if (ModelState.IsValid)
            {
                try
                {
                    await _categoryRepository.UpdateAsync(category);
                    await _categoryRepository.SaveAsync();
                    TempData["SuccessMessage"] = "Category updated successfully!";
                    return RedirectToAction(nameof(Categories));
                }
                catch (Exception ex)
                {
                    TempData["Message"] = $"Error: {ex.Message}";
                }
            }
            return View(category);
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("DeleteCategory")]
        public async Task<IActionResult> DeleteCategoryConfirmed(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);

                if (category != null)
                {
                    await _categoryRepository.DeleteAsync(category.CategoryId);
                    await _categoryRepository.SaveAsync();

                    TempData["SuccessMessage"] = $"Category '{category.Name}' deleted successfully!";
                }
                else
                {
                    TempData["Message"] = "Category not found";
                }
            }
            catch (DbUpdateException dbEx)
            {
                var innerMessage = dbEx.InnerException?.Message;
                if (dbEx.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Message"] = "⚠️ Cannot delete this category because it contains products. Please remove or reassign them first.";
                }
                else
                {
                    TempData["Message"] = $"Error deleting category: {innerMessage}";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error deleting category: {ex.Message}";
            }

            return RedirectToAction(nameof(Categories));
        }
        public async Task<IActionResult> Orders(int page = 1)
        {
            int pageSize = 10;
            var orders = await _orderRepository.GetAllAsync();
            var pagedOrders = orders.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)orders.Count() / pageSize);

            return View(pagedOrders);
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _orderRepository.GetOrderWithItemsAsync(id);
            if (order == null)
            {
                TempData["Message"] = "Order not found";
                return RedirectToAction(nameof(Orders));
            }

            var items = await _orderRepository.GetOrderItemsByOrderAsync(id);
            var itemsList = items.ToList();

            foreach (var item in itemsList)
            {
                if (item.Product == null && item.ProductId > 0)
                {
                    item.Product = await _productRepository.GetByIdAsync(item.ProductId);
                }
            }

            ViewBag.Items = itemsList;
            return View(order);
        }
    }
}
