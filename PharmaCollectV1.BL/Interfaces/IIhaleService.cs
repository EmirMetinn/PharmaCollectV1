using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IIhaleService
    {
        Task<List<IhaleDTO>> GetAllAsync();
        Task<IhaleDTO> GetByIdAsync(int id);
        Task<List<IhaleDTO>> GetAvailableIhalelerAsync(int eczaneId);
        Task AddAsync(IhaleDTO dto);
        Task UpdateAsync(IhaleDTO dto);
        Task DeleteAsync(IhaleDTO dto);
        Task<List<IhaleDTO>> GetSurucuyeAtanmisIhaleleriAsync(int surucuId);
        
        Task<List<IhaleDTO>> GetSurucununBekleyenIhaleleriAsync(int surucuId);
        Task<List<IhaleDTO>> GetSurucununTumIhaleleriAsync(int surucuId);

    }
} 