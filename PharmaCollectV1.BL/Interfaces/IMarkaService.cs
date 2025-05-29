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
        Task DeleteAsync(MarkaDTO dto);
    }
} 