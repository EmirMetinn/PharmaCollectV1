using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IYakinIlceService
    {
        Task<List<YakinIlceDTO>> GetAllAsync();
        Task<YakinIlceDTO> GetByIdAsync(int id);
        Task AddAsync(YakinIlceDTO dto);
        Task UpdateAsync(YakinIlceDTO dto);
        Task DeleteAsync(YakinIlceDTO dto);
        
       
    }
} 