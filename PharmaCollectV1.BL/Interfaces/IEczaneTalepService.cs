using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    public interface IEczaneTalepService
    {
        Task<List<EczaneTalepDTO>> GetAllAsync();
        Task<EczaneTalepDTO> GetByIdAsync(int id);
        Task AddAsync(EczaneTalepDTO dto);
        Task UpdateAsync(EczaneTalepDTO dto);
        Task DeleteAsync(EczaneTalepDTO dto);
        Task<List<EczaneTalepDTO>> GetByEczaneIdAsync(int eczaneId); 


    }
} 