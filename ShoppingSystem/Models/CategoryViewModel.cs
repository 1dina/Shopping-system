namespace ShoppingSystem.Models
{
    public class CategoryViewModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public IEnumerable<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
        public IEnumerable<CategoryViewModel> SubCategories { get; set; } = new List<CategoryViewModel>();
    }

    public class CategoryListViewModel
    {
        public IEnumerable<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
        public IEnumerable<CategoryViewModel> RootCategories { get; set; } = new List<CategoryViewModel>();
    }
}
