using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIhaleIlceService
    {
        Task<List<IhaleIlceDTO>> GetAllAsync();
        Task<IhaleIlceDTO> GetByIdAsync(int id);
        Task AddAsync(IhaleIlceDTO dto);
        Task UpdateAsync(IhaleIlceDTO dto);
        Task DeleteAsync(IhaleIlceDTO dto);
        
       
    }
} 