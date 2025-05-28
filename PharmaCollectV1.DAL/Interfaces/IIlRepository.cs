using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IIlRepository : IRepository<Il>
    {
        Task<IEnumerable<Il>> GetIllerWithIlcelerAsync();
        Task<Il> GetIlWithIlcelerAsync(int ilId);
    }
} 