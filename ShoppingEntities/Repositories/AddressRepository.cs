using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ShoppingEntities.Entities;

namespace ShoppingEntities.Repositories
{
    public class AddressRepository : Repository<Address>, IAddressRepository
    {
        public AddressRepository(ShoppingContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Address>> GetAddressesByUserAsync(string userId)
        {
            return await _dbSet
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }
    }
}
