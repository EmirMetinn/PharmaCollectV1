using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class KullaniciRepository : GenericRepository<Kullanici>, IKullaniciRepository
    {
        public KullaniciRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<Kullanici?> GetByEmailAsync(string email)
        {
            return await _context.Set<Kullanici>()
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k => k.EPosta == email);
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _context.Set<Kullanici>()
                .AnyAsync(k => k.EPosta == email);
        }

        public async Task<List<Kullanici>> GetByRolIdAsync(int rolId)
        {
            return await _context.Set<Kullanici>()
                .Include(k => k.Rol)
                .Where(k => k.RolId == rolId)
                .ToListAsync();
        }
    }
} 