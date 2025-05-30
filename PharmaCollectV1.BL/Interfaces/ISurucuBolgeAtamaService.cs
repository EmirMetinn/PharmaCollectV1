using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ISurucuBolgeAtamaService
    {
        Task<List<SurucuBolgeAtamaDTO>> GetAllAsync();
        Task<SurucuBolgeAtamaDTO?> GetByIdAsync(int id);
        Task<List<SurucuBolgeAtamaDTO>> GetBySurucuIdAsync(int surucuId);
        Task<List<SurucuBolgeAtamaDTO>> GetByIlceIdAsync(int ilceId);
        Task DeleteAsync(SurucuBolgeAtamaDTO dto);
        Task UpdateAsync(SurucuBolgeAtamaDTO dto);
        Task AddAsync(SurucuBolgeAtamaDTO dto);
        
    }
} 