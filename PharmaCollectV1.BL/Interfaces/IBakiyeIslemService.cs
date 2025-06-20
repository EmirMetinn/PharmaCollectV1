using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IBakiyeIslemService
    {
        Task<List<BakiyeIslemDTO>> GetAllAsync();
        Task<BakiyeIslemDTO> GetByIdAsync(int id);
        Task<List<BakiyeIslemDTO>> GetByEczaneIdAsync(int eczaneId);
        Task AddAsync(BakiyeIslemDTO dto);
        Task UpdateAsync(BakiyeIslemDTO dto);
        Task DeleteAsync(BakiyeIslemDTO dto);
    }
} 