using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class SurucuBolgeAtamaRepository : GenericRepository<SurucuBolgeAtama>, ISurucuBolgeAtamaRepository
    {
        public SurucuBolgeAtamaRepository(PharmaCollectDbContext context) : base(context)
        {
        }
    }
}
