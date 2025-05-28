using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class BakiyeIslemRepository : GenericRepository<BakiyeIslem>, IBakiyeIslemRepository
    {
        public BakiyeIslemRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<BakiyeIslem>> GetEczaneIslemlerAsync(int eczaneId)
        {
            return await _dbSet
                .Where(bi => bi.EczaneId == eczaneId)
                .Include(bi => bi.IslemTuru)
                .OrderByDescending(bi => bi.IslemTarihi)
                .ToListAsync();
        }

        public async Task<decimal> GetToplamBakiyeAsync(int eczaneId)
        {
            return await _dbSet
                .Where(bi => bi.EczaneId == eczaneId)
                .SumAsync(bi => bi.Tutar);
        }

        public async Task<IEnumerable<BakiyeIslem>> GetSonIslemlerAsync(int eczaneId, int adet = 10)
        {
            return await _dbSet
                .Where(bi => bi.EczaneId == eczaneId)
                .Include(bi => bi.IslemTuru)
                .OrderByDescending(bi => bi.IslemTarihi)
                .Take(adet)
                .ToListAsync();
        }
    }
} 