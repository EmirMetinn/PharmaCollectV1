using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IRolService
    {
        Task<List<RolDTO>> GetAllAsync();
        Task<RolDTO> GetByIdAsync(int id);
        Task AddAsync(RolDTO dto);
        Task UpdateAsync(RolDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<RolDTO> GetByRolAdiAsync(string rolAdi);
        Task<List<RolDTO>> GetByYetkiSeviyesiAsync(int yetkiSeviyesi);
        Task<List<RolDTO>> GetAktifRollerAsync();
        Task<bool> RolAdiVarMiAsync(string rolAdi);
    }
} 