using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    public class UrunRepository : GenericRepository<Urun>, IUrunRepository
    {
        public UrunRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Urun>> GetAllWithIncludesAsync()
        {
            return await _context.Set<Urun>()
                .Include(u => u.Marka)
                .Include(u => u.Kategori)
                .ToListAsync();
        }

        public async Task<Urun?> GetByIdWithIncludesAsync(int id)
        {
            return await _context.Set<Urun>()
                .Include(u => u.Marka)
                .Include(u => u.Kategori)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
} 