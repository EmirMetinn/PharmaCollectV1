using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ITeslimatService
    {
        Task<List<TeslimatDTO>> GetAllAsync();
        Task<TeslimatDTO> GetByIdAsync(int id);
        Task AddAsync(TeslimatDTO dto);
        Task UpdateAsync(TeslimatDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<TeslimatDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<List<TeslimatDTO>> GetBySurucuIdAsync(int surucuId);
        Task<List<TeslimatDTO>> GetByDurumAsync(string durum);
        Task<List<TeslimatDTO>> GetByTarihAralikAsync(System.DateTime baslangic, System.DateTime bitis);
    }
} 