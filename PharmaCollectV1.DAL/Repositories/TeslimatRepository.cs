using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class TeslimatRepository : GenericRepository<Teslimat>, ITeslimatRepository
    {
        public TeslimatRepository(PharmaCollectDbContext context) : base(context)
        {

        }
        public async Task<List<Teslimat>> GetBy(TeslimatDurum durum)
        {
            return await _context.Teslimat.Where(t => t.Durum == durum).ToListAsync();
        }

    }
} 