using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IBakiyeIslemService
    {
        Task<List<BakiyeIslemDTO>> GetAllAsync();
        Task<BakiyeIslemDTO> GetByIdAsync(int id);
        Task AddAsync(BakiyeIslemDTO dto);
        Task UpdateAsync(BakiyeIslemDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<BakiyeIslemDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<List<BakiyeIslemDTO>> GetByIslemTuruAsync(string islemTuru);
        Task<List<BakiyeIslemDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis);
        Task<decimal> GetToplamBakiyeAsync(int eczaneId);
        Task<List<BakiyeIslemDTO>> GetSonIslemlerAsync(int eczaneId, int adet);
        Task<bool> BakiyeYeterliMiAsync(int eczaneId, decimal tutar);
        Task<BakiyeIslemDTO> BakiyeEkleAsync(int eczaneId, decimal tutar, string aciklama);
        Task<BakiyeIslemDTO> BakiyeDusAsync(int eczaneId, decimal tutar, string aciklama);
    }
} 