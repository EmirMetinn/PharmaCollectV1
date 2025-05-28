using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ISatisIlanService
    {
        Task<List<SatisIlanDTO>> GetAllAsync();
        Task<SatisIlanDTO> GetByIdAsync(int id);
        Task AddAsync(SatisIlanDTO dto);
        Task UpdateAsync(SatisIlanDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<SatisIlanDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<List<SatisIlanDTO>> GetByUrunIdAsync(int urunId);
        Task<List<SatisIlanDTO>> GetByDurumAsync(string durum);
        Task<List<SatisIlanDTO>> GetAktifIlanlarAsync();
        Task<List<SatisIlanDTO>> GetByFiyatAralikAsync(decimal minFiyat, decimal maxFiyat);
        Task<List<SatisIlanDTO>> GetByIlceIdAsync(int ilceId);
    }
} 