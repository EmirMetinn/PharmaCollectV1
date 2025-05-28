using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIslemTuruService
    {
        Task<List<IslemTuruDTO>> GetAllAsync();
        Task<IslemTuruDTO> GetByIdAsync(int id);
        Task AddAsync(IslemTuruDTO dto);
        Task UpdateAsync(IslemTuruDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<IslemTuruDTO> GetByKodAsync(string kod);
        Task<List<IslemTuruDTO>> GetByKategoriAsync(string kategori);
        Task<List<IslemTuruDTO>> GetAktifIslemTurleriAsync();
    }
} 