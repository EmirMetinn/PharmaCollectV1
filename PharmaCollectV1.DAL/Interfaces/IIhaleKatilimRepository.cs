using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IIhaleKatilimRepository : IRepository<IhaleKatilim>
    {
        Task<List<IhaleKatilim>> GetByIhaleIdAsync(int ihaleId);
        Task<List<IhaleKatilim>> GetByEczaneIdAsync(int eczaneId);
        Task<bool> HasParticipatedAsync(int ihaleId, int eczaneId);
    }
} 