using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class EczaneTalepRepository : GenericRepository<EczaneTalep>, IEczaneTalepRepository
    {
        public EczaneTalepRepository(PharmaCollectDbContext context) : base(context)
        {
            

        }


    }
} 