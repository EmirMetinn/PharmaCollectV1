using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class SistemAyarRepoistory : GenericRepository<SistemAyar>, ISistemAyarRepository
    {
        public SistemAyarRepoistory(PharmaCollectDbContext context) : base(context)
        {
        }
    }
}
