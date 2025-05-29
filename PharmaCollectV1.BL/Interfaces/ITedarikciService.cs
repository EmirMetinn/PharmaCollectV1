using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ITedarikciService
    {
        Task<List<TedarikciDTO>> GetAllAsync();
        Task<TedarikciDTO> GetByIdAsync(int id);
        Task AddAsync(TedarikciDTO dto);
        Task UpdateAsync(TedarikciDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<TedarikciDTO>> GetByIlceIdAsync(int ilceId);
        Task<List<TedarikciDTO>> GetAktifTedarikcilerAsync();
        Task<List<TedarikciDTO>> GetByUrunKategoriAsync(int kategoriId);
    }
} 