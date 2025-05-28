using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class PremiumUyelikRepository : GenericRepository<PremiumUyelik>, IPremiumUyelikRepository
    {
        public PremiumUyelikRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<bool> HasActiveUyelikAsync(int eczaneId)
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .AnyAsync(pu => pu.EczaneId == eczaneId && 
                               pu.BaslangicTarihi <= now && 
                               pu.BitisTarihi >= now);
        }

        public async Task<PremiumUyelik> GetActiveUyelikAsync(int eczaneId)
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .FirstOrDefaultAsync(pu => pu.EczaneId == eczaneId && 
                                         pu.BaslangicTarihi <= now && 
                                         pu.BitisTarihi >= now);
        }

        public async Task<IEnumerable<PremiumUyelik>> GetUyelikGecmisiAsync(int eczaneId)
        {
            return await _dbSet
                .Where(pu => pu.EczaneId == eczaneId)
                .OrderByDescending(pu => pu.BaslangicTarihi)
                .ToListAsync();
        }
    }
} 