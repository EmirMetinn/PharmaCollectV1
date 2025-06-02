using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ITeslimatService
    {
        Task<List<TeslimatDTO>> GetAllAsync();
        Task<TeslimatDTO> GetByIdAsync(int id);
        Task AddAsync(TeslimatDTO dto);
        Task UpdateAsync(TeslimatDTO dto);
        Task DeleteAsync(TeslimatDTO dto);
        
        // Özel metodlar
        Task<List<TeslimatDTO>> GetByEczaneIdAsync(int eczaneId);
        Task<List<TeslimatDTO>> GetBySurucuIdAsync(int surucuId);
        Task<List<TeslimatDTO>> GetByDurumAsync(TeslimatDurum durum);
        Task<List<TeslimatDTO>> GetIhaleTeslimatlarAsync(int ihaleId, int surucuId);
        Task TeslimatDurumunuGuncelle(int teslimatId, string yeniDurum);
        Task TopluTeslimatDurumunuGuncelle(int ihaleId, int surucuId, string yeniDurum);
        Task IhaleTeslimatlariniBitir(int ihaleId, int surucuId);
    }
} 