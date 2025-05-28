using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IPremiumUyelikService
    {
        Task<List<PremiumUyelikDTO>> GetAllAsync();
        Task<PremiumUyelikDTO> GetByIdAsync(int id);
        Task AddAsync(PremiumUyelikDTO dto);
        Task UpdateAsync(PremiumUyelikDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<PremiumUyelikDTO> GetByEczaneIdAsync(int eczaneId);
        Task<List<PremiumUyelikDTO>> GetAktifUyeliklerAsync();
        Task<List<PremiumUyelikDTO>> GetSonaErenUyeliklerAsync();
        Task<List<PremiumUyelikDTO>> GetByBaslangicTarihiAralikAsync(System.DateTime baslangic, System.DateTime bitis);
        Task<List<PremiumUyelikDTO>> GetByBitisTarihiAralikAsync(System.DateTime baslangic, System.DateTime bitis);
    }
} 