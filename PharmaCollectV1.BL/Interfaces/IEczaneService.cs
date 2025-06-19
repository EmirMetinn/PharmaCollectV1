using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IEczaneService
    {
        Task<List<EczaneDTO>> GetAllAsync();
        Task<EczaneDTO> GetByIdAsync(int id);
        Task AddAsync(EczaneDTO dto);
        Task UpdateAsync(EczaneDTO dto);
        Task DeleteAsync(EczaneDTO dto);
        Task<EczaneDTO> GetByKullaniciIdAsync(string kullaniciId);
        Task<List<EczaneDTO>> GetPendingBasvurularAsync();
        Task OnaylaAsync(int id);
        Task ReddetAsync(int id);
    }
}
