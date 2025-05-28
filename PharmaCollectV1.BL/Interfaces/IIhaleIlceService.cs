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
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<IhaleIlceDTO>> GetByIhaleIdAsync(int ihaleId);
        Task<List<IhaleIlceDTO>> GetByIlceIdAsync(int ilceId);
        Task<bool> IlceIhaledeMiAsync(int ihaleId, int ilceId);
        Task<List<IhaleIlceDTO>> GetAktifIhalelerinIlceleriAsync();
        Task TopluIlceEkleAsync(int ihaleId, List<int> ilceIdler);
    }
} 