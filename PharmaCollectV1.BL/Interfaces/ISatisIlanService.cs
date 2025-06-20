using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface ISatisIlanService
    {
        Task<List<SatisIlanDTO>> GetAllAsync();
        Task<SatisIlanDTO> GetByIdAsync(int id);
        Task<List<SatisIlanDTO>> GetByEczaneIdAsync(int eczaneId);
        Task AddAsync(SatisIlanDTO dto);
        Task UpdateAsync(SatisIlanDTO dto);
        Task DeleteAsync(SatisIlanDTO dto);
        
       
    }
} 