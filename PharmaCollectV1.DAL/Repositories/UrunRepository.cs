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
    }
} 