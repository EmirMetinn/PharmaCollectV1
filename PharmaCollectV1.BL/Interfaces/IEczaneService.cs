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
        Task<int> GetAktifIhaleSayisiAsync(int eczaneId);

        Task<int> GetBekleyenKatilimSayisiAsync(int eczaneId);

        Task<int> GetTicketSayisiAsync(int eczaneId);

        Task<decimal> GetToplamKazancAsync(int eczaneId);
    }
}
