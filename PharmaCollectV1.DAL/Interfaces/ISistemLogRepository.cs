using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface ISistemLogRepository : IRepository<SistemLog>
    {
        Task<IEnumerable<SistemLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<SistemLog>> GetLogsByUserAsync(int kullaniciId);
    }
}
 