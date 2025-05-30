using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

internal class KategoriRepository : GenericRepository<Kategori>, IKategoriRepository
{

    public KategoriRepository(PharmaCollectDbContext context) : base(context)
    {
    }
}

