using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class BakiyeIslemRepository : GenericRepository<BakiyeIslem>, IBakiyeIslemRepository
    {
        public BakiyeIslemRepository(PharmaCollectDbContext context) : base(context)
        {
        }
    }
} 