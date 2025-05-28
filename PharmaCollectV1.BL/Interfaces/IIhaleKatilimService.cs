using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIhaleKatilimService
    {
        Task<List<IhaleKatilimDTO>> GetAllAsync();
        Task<IhaleKatilimDTO?> GetByIdAsync(int id);
        Task<List<IhaleKatilimDTO>> GetByIhaleIdAsync(int ihaleId);
        Task<List<IhaleKatilimDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<bool> HasParticipatedAsync(int ihaleId, int eczaneId);
        Task<IhaleKatilimDTO> AddAsync(IhaleKatilimDTO entity);
        Task UpdateAsync(int id, IhaleKatilimDTO entity);
        Task DeleteAsync(int id);
        Task<bool> SubmitBidAsync(int ihaleId, int eczaneId, decimal teklifFiyati);
    }
} 