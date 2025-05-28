using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface ITeslimatRepository : IRepository<Teslimat>
    {
        Task<IEnumerable<Teslimat>> GetAktifTeslimatlarAsync();
        Task<IEnumerable<Teslimat>> GetSurucuTeslimatlarAsync(int surucuId);
        Task<IEnumerable<Teslimat>> GetEczaneTeslimatlarAsync(int eczaneId);
        Task<bool> HasTeslimatInProgressAsync(int ihaleKatilimId);
    }
} 