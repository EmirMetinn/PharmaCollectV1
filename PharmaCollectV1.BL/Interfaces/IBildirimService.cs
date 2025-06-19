using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IBildirimService
    {
        Task<List<BildirimDTO>> GetByEczaneIdAsync(int eczaneId);
        Task AddAsync(BildirimDTO dto);
        Task OkunduYapAsync(int bildirimId);
    }
}
