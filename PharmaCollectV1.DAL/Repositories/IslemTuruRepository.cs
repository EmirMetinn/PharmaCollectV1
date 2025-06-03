using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    public class IslemTuruRepository : GenericRepository<IslemTuru>, IIslemTuruRepository
    {
        public IslemTuruRepository(PharmaCollectDbContext context) : base(context)
        {
        }
    }
} 