using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IOdemeGecmisiRepository : IRepository<OdemeGecmisi>
    {
        Task<IEnumerable<OdemeGecmisi>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<OdemeGecmisi>> GetByEczaneAsync(int eczaneId);
        Task<IEnumerable<OdemeGecmisi>> GetByOdemeSekliAsync(string odemeSekli);
        Task<IEnumerable<OdemeGecmisi>> GetByDurumAsync(string durum);
        Task<decimal> GetToplamOdemeAsync(int eczaneId);
        Task<OdemeGecmisi> GetByIslemKodAsync(string islemKod);
    }
} 