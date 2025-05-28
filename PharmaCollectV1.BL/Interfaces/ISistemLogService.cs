using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface ISistemLogService
    {
        Task<List<SistemLog>> GetAllAsync();
        Task<SistemLog?> GetByIdAsync(int id);
        Task<List<SistemLog>> GetByKullaniciIdAsync(int kullaniciId);
        Task<List<SistemLog>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis);
        Task LogEkleAsync(string islem, string aciklama, int? kullaniciId = null);
        Task<List<SistemLog>> GetByIslemAsync(string islem);
        
        // Özel metodlar
        Task<List<SistemLog>> GetByLogTuruAsync(string logTuru);
        Task<List<SistemLog>> GetByIpAdresAsync(string ipAdres);
        Task<List<SistemLog>> GetSonLoglarAsync(int adet);
        Task<List<SistemLog>> GetByHataKoduAsync(string hataKodu);
    }
} 