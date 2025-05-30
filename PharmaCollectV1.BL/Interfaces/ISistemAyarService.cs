using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ISistemAyarService
    {
        Task<List<SistemAyarDTO>> GetAllAsync();
        Task<SistemAyarDTO> GetByIdAsync(int id);
        Task AddAsync(SistemAyarDTO dto);
        Task UpdateAsync(SistemAyarDTO dto);
        Task DeleteAsync(SistemAyarDTO dto);
        
        
    }
} 