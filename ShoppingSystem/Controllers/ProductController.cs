using Microsoft.AspNetCore.Mvc;
using ShoppingEntities.Repositories;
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

        public async Task<IActionResult> Index(int page = 1, string search = "")
        {
            try
            {
                int pageSize = 9; 

        var allProducts = await _productRepository.GetAllAsync();
        allProducts = allProducts.Where(p => p.IsActive).ToList();

                if (!string.IsNullOrEmpty(search))
                {
                    allProducts = allProducts
                        .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                   p.SKU.Contains(search, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    ViewBag.SearchQuery = search;
                }

                int totalProducts = allProducts.Count();
        int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

                if (page< 1) page = 1;
                if (page > totalPages && totalPages > 0) page = totalPages;

                var pagedProducts = allProducts
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();


                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalProducts = totalProducts;

                return View(pagedProducts);
}
            catch (Exception ex)
            {

    return View(new List<ShoppingEntities.Entities.Product>());
}
        }

        public async Task<IActionResult> Details(int id)
{

    try
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        if (!product.IsActive)
        {
            return NotFound("This product is no longer available");
        }

        return View(product);
    }
    catch (Exception ex)
    {
        return BadRequest();
    }
}
    }
}
