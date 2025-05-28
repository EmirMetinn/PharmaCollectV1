using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IOdemeGecmisiService
    {
        Task<List<OdemeGecmisiDTO>> GetAllAsync();
        Task<OdemeGecmisiDTO> GetByIdAsync(int id);
        Task AddAsync(OdemeGecmisiDTO dto);
        Task UpdateAsync(OdemeGecmisiDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<OdemeGecmisiDTO>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis);
        Task<List<OdemeGecmisiDTO>> GetByEczaneAsync(int eczaneId);
        Task<List<OdemeGecmisiDTO>> GetByOdemeSekliAsync(string odemeSekli);
        Task<List<OdemeGecmisiDTO>> GetByDurumAsync(string durum);
        Task<decimal> GetToplamOdemeAsync(int eczaneId);
        Task<OdemeGecmisiDTO> GetByIslemKodAsync(string islemKod);
        Task<bool> OdemeOnaylaAsync(int odemeId);
        Task<bool> OdemeIptalAsync(int odemeId, string iptalNedeni);
    }
} 