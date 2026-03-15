namespace ShoppingEntities.Repositories
{
    using ShoppingEntities.Entities;

    namespace ShoppingRepositories.Repositories
    {
        public interface IProductRepository : IRepository<Product>
        {
            Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
            Task<IEnumerable<Product>> SearchProductsAsync(string searchQuery);
            Task<IEnumerable<Product>> GetProductsWithPaginationAsync(
                int page,
                int pageSize,
                int? categoryId = null,
                string? searchQuery = null,
                string? sortBy = null);
            Task<int> GetProductCountAsync(int? categoryId = null, string? searchQuery = null);
            Task<Product?> GetProductBySkuAsync(string sku);
            Task<IEnumerable<Product>> GetRelatedProductsAsync(int categoryId, int currentProductId, int count = 5);
        }
    }
}
