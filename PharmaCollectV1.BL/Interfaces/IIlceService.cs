using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIlceService
    {
        Task<List<IlceDTO>> GetAllAsync();
        Task<IlceDTO> GetByIdAsync(int id);
        Task AddAsync(IlceDTO dto);
        Task UpdateAsync(IlceDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<IlceDTO>> GetByIlIdAsync(int ilId);
        Task<IlceDTO> GetByIlKodAndIlceKodAsync(string ilKod, string ilceKod);
    }
} 