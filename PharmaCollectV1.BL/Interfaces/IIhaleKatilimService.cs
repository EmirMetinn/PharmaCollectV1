using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIhaleKatilimService
    {
        Task<List<IhaleKatilimDTO>> GetAllAsync();
        Task<IhaleKatilimDTO?> GetByIdAsync(int id);
        Task<List<IhaleKatilimDTO>> GetByIhaleIdAsync(int ihaleId);
        Task<List<IhaleKatilimDTO>> GetByEczaneIdAsync(int eczaneId);
        Task AddAsync(IhaleKatilimDTO dto);
        Task UpdateAsync(IhaleKatilimDTO dto);
        Task DeleteAsync(IhaleKatilimDTO dto);

    }
} 