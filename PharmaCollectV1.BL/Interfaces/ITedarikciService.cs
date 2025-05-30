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
        Task DeleteAsync(TedarikciDTO dto);
    }
} 