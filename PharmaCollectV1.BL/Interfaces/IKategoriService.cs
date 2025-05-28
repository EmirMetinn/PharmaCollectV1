using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IKategoriService
    {
        Task<List<KategoriDTO>> GetAllAsync();
        Task<KategoriDTO> GetByIdAsync(int id);
        Task AddAsync(KategoriDTO dto);
        Task UpdateAsync(KategoriDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<KategoriDTO>> GetAktifKategorilerAsync();
        Task<List<KategoriDTO>> GetByUstKategoriIdAsync(int? ustKategoriId);
        Task<List<KategoriDTO>> SearchByNameAsync(string searchTerm);
    }
} 