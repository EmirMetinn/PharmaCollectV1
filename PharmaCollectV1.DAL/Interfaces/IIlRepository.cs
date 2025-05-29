using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IIlRepository : IRepository<Il>
    {
        public Task<IEnumerable<Il>> GetIllerWithIlcelerAsync();
        public Task<Il> GetIlWithIlcelerAsync(int ilId);
    }
} 