using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    public interface IUrunRepository : IRepository<Urun>
    {
        Task<IEnumerable<Urun>> GetAllWithIncludesAsync();
        Task<Urun?> GetByIdWithIncludesAsync(int id);
    }
} 