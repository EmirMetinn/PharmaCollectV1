using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class IhaleKatilimRepository : GenericRepository<IhaleKatilim>, IIhaleKatilimRepository
    {
        public IhaleKatilimRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<List<IhaleKatilim>> GetByIhaleIdAsync(int ihaleId)
        {
            return await _context.Set<IhaleKatilim>()
                .Include(ik => ik.Eczane)
                .Where(ik => ik.IhaleId == ihaleId)
                .ToListAsync();
        }

        public async Task<List<IhaleKatilim>> GetByEczaneIdAsync(int eczaneId)
        {
            return await _context.Set<IhaleKatilim>()
                .Include(ik => ik.Ihale)
                .Where(ik => ik.EczaneId == eczaneId)
                .ToListAsync();
        }

        public async Task<bool> HasParticipatedAsync(int ihaleId, int eczaneId)
        {
            return await _context.Set<IhaleKatilim>()
                .AnyAsync(ik => ik.IhaleId == ihaleId && ik.EczaneId == eczaneId);
        }
    }
} 