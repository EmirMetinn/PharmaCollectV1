using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ISurucuService
    {
        Task<List<SurucuDTO>> GetAllAsync();
        Task<SurucuDTO> GetByIdAsync(int id);
        Task AddAsync(SurucuDTO dto);
        Task UpdateAsync(SurucuDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<SurucuDTO>> GetAvailableDriversAsync();
        Task<List<SurucuDTO>> GetByBolgeAsync(int bolgeId);
        Task<bool> IsAvailableForDeliveryAsync(int surucuId);
        Task AssignToBolgeAsync(int surucuId, int bolgeId);
        Task<List<SurucuDTO>> GetByDurumAsync(string durum);
    }
} 