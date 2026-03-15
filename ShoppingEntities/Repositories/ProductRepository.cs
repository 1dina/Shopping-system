using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ShoppingEntities.Entities;
using ShoppingEntities.Repositories.ShoppingRepositories.Repositories;

namespace ShoppingEntities.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ShoppingContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchQuery)
        {
            var query = searchQuery.ToLower();
            return await _dbSet
                .Where(p => p.Name.ToLower().Contains(query) ||
                            p.SKU.ToLower().Contains(query))
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsWithPaginationAsync(
            int page,
            int pageSize,
            int? categoryId = null,
            string? searchQuery = null,
            string? sortBy = null)
        {
            var query = _dbSet.Include(p => p.Category).AsQueryable();

            // Filter by category
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var searchLower = searchQuery.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    p.SKU.ToLower().Contains(searchLower));
            }

            // Sorting
            query = sortBy switch
            {
                "price-asc" => query.OrderBy(p => p.Price),
                "price-desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Name) // default
            };

            // Pagination
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetProductCountAsync(int? categoryId = null, string? searchQuery = null)
        {
            var query = _dbSet.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var searchLower = searchQuery.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    p.SKU.ToLower().Contains(searchLower));
            }

            return await query.CountAsync();
        }

        public async Task<Product?> GetProductBySkuAsync(string sku)
        {
            return await _dbSet
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public async Task<IEnumerable<Product>> GetRelatedProductsAsync(int categoryId, int currentProductId, int count = 5)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId && p.ProductId != currentProductId)
                .Include(p => p.Category)
                .Take(count)
                .ToListAsync();
        }
    }
}
