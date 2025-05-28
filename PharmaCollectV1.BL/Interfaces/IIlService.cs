using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIlService
    {
        Task<List<IlDTO>> GetAllAsync();
        Task<IlDTO> GetByIdAsync(int id);
        Task AddAsync(IlDTO dto);
        Task UpdateAsync(IlDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<IlDTO> GetByKodAsync(string kod);
        Task<List<string>> GetIlcelerByIlIdAsync(int ilId);
    }
} 