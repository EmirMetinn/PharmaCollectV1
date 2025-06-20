using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    public class PremiumUyelikRepository : GenericRepository<PremiumUyelik>, IPremiumUyelikRepository
    {
        public PremiumUyelikRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PremiumUyelik>> GetAllWithIncludes()
        {
            return await _context.Set<PremiumUyelik>()
                .Include(p => p.Eczane)
                .ToListAsync();
        }

        public async Task<PremiumUyelik?> GetByIdWithIncludes(int id)
        {
            return await _context.Set<PremiumUyelik>()
                .Include(p => p.Eczane)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
} 