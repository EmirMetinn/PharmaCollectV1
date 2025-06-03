using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.DAL.Repositories
{
    public class YakinIlceRepository : GenericRepository<YakinIlce>, IYakinIlceRepository
    {
        public YakinIlceRepository(PharmaCollectDbContext context) : base(context)
        {
        }
    }
}