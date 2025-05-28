using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ISurucuBolgeAtamaService
    {
        Task<List<SurucuBolgeAtamaDTO>> GetAllAsync();
        Task<SurucuBolgeAtamaDTO?> GetByIdAsync(int id);
        Task<List<SurucuBolgeAtamaDTO>> GetBySurucuIdAsync(int surucuId);
        Task<List<SurucuBolgeAtamaDTO>> GetByIlceIdAsync(int ilceId);
        Task<SurucuBolgeAtamaDTO> AddAsync(SurucuBolgeAtamaCreateDTO entity);
        Task UpdateAsync(int id, SurucuBolgeAtamaUpdateDTO entity);
        Task DeleteAsync(int id);
    }
} 