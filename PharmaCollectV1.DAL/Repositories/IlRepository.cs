using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class IlRepository : GenericRepository<Il>, IIlRepository
    {
        public IlRepository(PharmaCollectDbContext context) : base(context)
        {

        }


    }
} 