namespace ShoppingSystem.Models
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SKU { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ProductListViewModel
    {
        public IEnumerable<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int? SelectedCategory { get; set; }
        public string? SearchQuery { get; set; }
    }

    public class ProductDetailViewModel
    {
        public ProductViewModel Product { get; set; } = new();
        public IEnumerable<ProductViewModel> RelatedProducts { get; set; } = new List<ProductViewModel>();
    }
}
