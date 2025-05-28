using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IMarkaService
    {
        Task<List<MarkaDTO>> GetAllAsync();
        Task<MarkaDTO> GetByIdAsync(int id);
        Task AddAsync(MarkaDTO dto);
        Task UpdateAsync(MarkaDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<MarkaDTO>> GetAktifMarkalarAsync();
        Task<List<MarkaDTO>> GetByKategoriIdAsync(int kategoriId);
        Task<List<MarkaDTO>> SearchByNameAsync(string searchTerm);
    }
} 