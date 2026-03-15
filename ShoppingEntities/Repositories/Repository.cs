using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ShoppingEntities.Repositories
{        public class Repository<T> : IRepository<T> where T : class
        {
            protected readonly ShoppingContext _context;
            protected readonly DbSet<T> _dbSet;

            public Repository(ShoppingContext context)
            {
                _context = context;
                _dbSet = context.Set<T>();
            }

            public virtual async Task<T?> GetByIdAsync(int id)
            {
                return await _dbSet.FindAsync(id);
            }

            public virtual async Task<IEnumerable<T>> GetAllAsync()
            {
                return await _dbSet.ToListAsync();
            }

            public virtual async Task<IEnumerable<T>> FindAsync(Func<T, bool> predicate)
            {
                return await Task.FromResult(_dbSet.Where(predicate).ToList());
            }

            public virtual async Task AddAsync(T entity)
            {
                await _dbSet.AddAsync(entity);
            }

            public virtual async Task UpdateAsync(T entity)
            {
                _dbSet.Update(entity);
                await Task.CompletedTask;
            }

            public virtual async Task DeleteAsync(int id)
            {
                var entity = await GetByIdAsync(id);
                if (entity != null)
                {
                    _dbSet.Remove(entity);
                }
            }

            public virtual async Task SaveAsync()
            {
                await _context.SaveChangesAsync();
            }
        }
    }

