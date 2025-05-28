using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class TeslimatRepository : GenericRepository<Teslimat>, ITeslimatRepository
    {
        public TeslimatRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Teslimat>> GetAktifTeslimatlarAsync()
        {
            return await _dbSet
                .Where(t => !t.TeslimEdildiMi)
                .Include(t => t.Surucu)
                .Include(t => t.IhaleKatilim)
                .ToListAsync();
        }

        public async Task<IEnumerable<Teslimat>> GetSurucuTeslimatlarAsync(int surucuId)
        {
            return await _dbSet
                .Where(t => t.SurucuId == surucuId)
                .Include(t => t.IhaleKatilim)
                .ToListAsync();
        }

        public async Task<IEnumerable<Teslimat>> GetEczaneTeslimatlarAsync(int eczaneId)
        {
            return await _dbSet
                .Include(t => t.IhaleKatilim)
                .Where(t => t.IhaleKatilim.EczaneId == eczaneId)
                .ToListAsync();
        }

        public async Task<bool> HasTeslimatInProgressAsync(int ihaleKatilimId)
        {
            return await _dbSet
                .AnyAsync(t => t.IhaleKatilimId == ihaleKatilimId && !t.TeslimEdildiMi);
        }
    }
} 