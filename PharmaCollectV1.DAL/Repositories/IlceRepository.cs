using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class IlceRepository : GenericRepository<Ilce>, IIlceRepository
    {
        public IlceRepository(PharmaCollectDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Ilce>> GetIlcelerByIlIdAsync(int ilId)
        {
            return await _dbSet
                .Where(i => i.IlId == ilId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ilce>> GetYakinIlcelerAsync(int ilceId)
        {
            var yakinIlceIds = await _context.YakinIlce
                .Where(yi => yi.IlceId == ilceId)
                .Select(yi => yi.YakinIlceId)
                .ToListAsync();

            return await _dbSet
                .Where(i => yakinIlceIds.Contains(i.Id))
                .ToListAsync();
        }

        public async Task<IEnumerable<Eczane>> GetEczanelerByIlceIdAsync(int ilceId)
        {
            return await _context.Eczane
                .Where(e => e.IlceId == ilceId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ilce>> GetAllWithIlAsync()
        {
            return await _dbSet
                .Include(i => i.Il)
                .ToListAsync();
        }
    }
} 