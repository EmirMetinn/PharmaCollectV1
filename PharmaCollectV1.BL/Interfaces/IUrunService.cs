using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IUrunService
    {
        Task<List<UrunDTO>> GetAllAsync();
        Task<UrunDTO> GetByIdAsync(int id);
        Task AddAsync(UrunDTO dto);
        Task UpdateAsync(UrunDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<UrunDTO>> GetByKategoriIdAsync(int kategoriId);
        Task<List<UrunDTO>> GetByMarkaIdAsync(int markaId);
        Task<List<UrunDTO>> GetAktifUrunlerAsync();
        Task<List<UrunDTO>> GetByBarkodAsync(string barkod);
        Task<List<UrunDTO>> SearchByNameAsync(string searchTerm);
    }
} 