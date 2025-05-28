using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class IhaleIlceRepository : GenericRepository<IhaleIlce>, IIhaleIlceRepository
    {
        public IhaleIlceRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<IhaleIlce>> GetIhaleninIlceleriAsync(int ihaleId)
        {
            return await _dbSet
                .Where(ii => ii.IhaleId == ihaleId)
                .Include(ii => ii.Ilce)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ihale>> GetIlceninIhaleleriAsync(int ilceId)
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Where(ii => ii.IlceId == ilceId)
                .Include(ii => ii.Ihale)
                .Where(ii => ii.Ihale.BitisTarihi >= now)
                .Select(ii => ii.Ihale)
                .ToListAsync();
        }


    }
} 