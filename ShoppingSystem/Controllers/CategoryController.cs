using Microsoft.AspNetCore.Mvc;
using ShoppingEntities.Repositories;

namespace ShoppingSystem.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryRepository.GetCategoryWithProductsAsync(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        public async Task<IActionResult> GetSubcategories(int parentId)
        {
            var subcategories = await _categoryRepository.GetSubCategoriesAsync(parentId);
            return Json(subcategories);
        }
    }
}
