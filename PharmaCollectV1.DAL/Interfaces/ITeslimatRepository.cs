using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface ITeslimatRepository : IRepository<Teslimat>
    {
        Task<List<Teslimat>> GetBy(TeslimatDurum durum);
    }
} 