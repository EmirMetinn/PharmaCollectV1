using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class OdemeGecmisiRepository : GenericRepository<OdemeGecmisi>, IOdemeGecmisiRepository
    {
        public OdemeGecmisiRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<OdemeGecmisi>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(o => o.Tarih >= startDate && o.Tarih <= endDate)
                .Include(o => o.Eczane)
                .OrderByDescending(o => o.Tarih)
                .ToListAsync();
        }

        public async Task<IEnumerable<OdemeGecmisi>> GetByEczaneAsync(int eczaneId)
        {
            return await _dbSet
                .Where(o => o.EczaneId == eczaneId)
                .OrderByDescending(o => o.Tarih)
                .ToListAsync();
        }

        public async Task<IEnumerable<OdemeGecmisi>> GetByOdemeSekliAsync(string odemeSekli)
        {
            return await _dbSet
                .Where(o => o.OdemeSekli == odemeSekli)
                .Include(o => o.Eczane)
                .OrderByDescending(o => o.Tarih)
                .ToListAsync();
        }

        public async Task<IEnumerable<OdemeGecmisi>> GetByDurumAsync(string durum)
        {
            return await _dbSet
                .Where(o => o.Durum == durum)
                .Include(o => o.Eczane)
                .OrderByDescending(o => o.Tarih)
                .ToListAsync();
        }

        public async Task<decimal> GetToplamOdemeAsync(int eczaneId)
        {
            return await _dbSet
                .Where(o => o.EczaneId == eczaneId)
                .SumAsync(o => o.Tutar);
        }

        public async Task<OdemeGecmisi> GetByIslemKodAsync(string islemKod)
        {
            return await _dbSet
                .Include(o => o.Eczane)
                .FirstOrDefaultAsync(o => o.IslemKod == islemKod);
        }
    }
} 