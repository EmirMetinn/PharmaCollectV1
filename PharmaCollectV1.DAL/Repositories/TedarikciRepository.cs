using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class TedarikciRepository : GenericRepository<Tedarikci>, ITedarikciRepository
    {
        public TedarikciRepository(PharmaCollectDbContext context) : base(context)
        {
        }
    }
} 