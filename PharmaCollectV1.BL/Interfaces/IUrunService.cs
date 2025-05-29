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
        Task DeleteAsync(UrunDTO dto);
    }
} 