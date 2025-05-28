using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IBakiyeIslemRepository : IRepository<BakiyeIslem>
    {
        Task<IEnumerable<BakiyeIslem>> GetEczaneIslemlerAsync(int eczaneId);
        Task<decimal> GetToplamBakiyeAsync(int eczaneId);
        Task<IEnumerable<BakiyeIslem>> GetSonIslemlerAsync(int eczaneId, int adet = 10);
    }
} 