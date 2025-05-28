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
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<YakinIlceDTO>> GetByIlceIdAsync(int ilceId);
        Task<List<YakinIlceDTO>> GetByMesafeAsync(double maxMesafe);
        Task<bool> IsYakinIlceAsync(int ilceId1, int ilceId2);
        Task<double> GetMesafeAsync(int ilceId1, int ilceId2);
    }
} 