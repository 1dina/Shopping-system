using Microsoft.AspNetCore.Mvc;
using ShoppingEntities.Repositories.ShoppingRepositories.Repositories;

namespace ShoppingSystem.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search, int page = 1)
        {
            int pageSize = 12;
            var products = await _productRepository.GetProductsWithPaginationAsync(
                page, pageSize, categoryId, search, "name");

            var count = await _productRepository.GetProductCountAsync(categoryId, search);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchQuery = search;

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            var relatedProducts = await _productRepository.GetRelatedProductsAsync(
                product.CategoryId, id);

            ViewBag.RelatedProducts = relatedProducts;
            return View(product);
        }

        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return RedirectToAction(nameof(Index));

            var products = await _productRepository.SearchProductsAsync(q);
            ViewBag.SearchQuery = q;
            return View("Index", products);
        }
    }
}
