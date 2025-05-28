using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIPGirisTakibiService
    {
        Task<List<IPGirisTakibiDTO>> GetAllAsync();
        Task<IPGirisTakibiDTO> GetByIdAsync(int id);
        Task AddAsync(IPGirisTakibiDTO dto);
        Task UpdateAsync(IPGirisTakibiDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<List<IPGirisTakibiDTO>> GetByKullaniciIdAsync(int kullaniciId);
        Task<List<IPGirisTakibiDTO>> GetByIpAdresAsync(string ipAdres);
        Task<List<IPGirisTakibiDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis);
        Task GirisKaydiEkleAsync(string ipAdres, int? kullaniciId = null, string? tarayiciBilgisi = null);
        Task<bool> IpAdresKontrolAsync(string ipAdres);
    }
} 