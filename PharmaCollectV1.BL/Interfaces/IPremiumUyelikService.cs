using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IPremiumUyelikService
    {
        Task<List<PremiumUyelikDTO>> GetAllAsync();
        Task<PremiumUyelikDTO> GetByIdAsync(int id);
        Task<PremiumUyelikDTO?> GetByEczaneIdAsync(int eczaneId);
        Task<bool> SatinAlAsync(int eczaneId, string paketTuru);
        Task AddAsync(PremiumUyelikDTO dto);
        Task UpdateAsync(PremiumUyelikDTO dto);
        Task DeleteAsync(PremiumUyelikDTO dto);
    }
} 