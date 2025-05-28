using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class SistemLogRepository : GenericRepository<SistemLog>, ISistemLogRepository
    {
        public SistemLogRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<SistemLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(sl => sl.Tarih >= startDate && 
                            sl.Tarih <= endDate)
                .OrderByDescending(sl => sl.Tarih)
                .ToListAsync();
        }

        public async Task<IEnumerable<SistemLog>> GetLogsByUserAsync(int kullaniciId)
        {
            return await _dbSet
                .Where(sl => sl.KullaniciId == kullaniciId)
                .OrderByDescending(sl => sl.Tarih)
                .ToListAsync();
        }


    }
} 