using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IEczaneTalepService
    {
        Task<List<EczaneTalepDTO>> GetAllAsync();
        Task<EczaneTalepDTO> GetByIdAsync(int id);
        Task AddAsync(EczaneTalepDTO dto);
        Task UpdateAsync(EczaneTalepDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<EczaneTalepDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<List<EczaneTalepDTO>> GetByUrunIdAsync(int urunId);
        Task<List<EczaneTalepDTO>> GetByDurumAsync(string durum);
        Task<List<EczaneTalepDTO>> GetAktifTaleplerAsync();
        Task<List<EczaneTalepDTO>> GetByTarihAralikAsync(System.DateTime baslangic, System.DateTime bitis);
    }
} 