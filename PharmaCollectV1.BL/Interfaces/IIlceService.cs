using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IIlceService
    {
        Task<List<IlceDTO>> GetAllAsync();
        Task<IlceDTO> GetByIdAsync(int id);
        Task AddAsync(IlceDTO dto);
        Task UpdateAsync(IlceDTO dto);
        Task DeleteAsync(IlceDTO dto);
        Task<IlceDTO> GetByNameAndIlIdAsync(string ilceAdi, int ilId);
    }
} 