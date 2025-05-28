using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIhaleService
    {
        Task<List<IhaleDTO>> GetAllAsync();
        Task<IhaleDTO> GetByIdAsync(int id);
        Task AddAsync(IhaleDTO dto);
        Task UpdateAsync(IhaleDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<IhaleDTO>> GetAktifIhalelerAsync();
        Task<List<IhaleDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<List<IhaleDTO>> GetByIlceIdAsync(int ilceId);
        Task<List<IhaleDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis);
        Task<List<IhaleDTO>> GetByDurumAsync(string durum);
        Task IhaleSonlandir(int ihaleId);
    }
} 