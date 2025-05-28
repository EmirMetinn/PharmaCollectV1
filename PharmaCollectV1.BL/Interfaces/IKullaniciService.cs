using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IKullaniciService
    {
        Task<List<KullaniciDTO>> GetAllAsync();
        Task<KullaniciDTO> GetByIdAsync(int id);
        Task AddAsync(KullaniciDTO dto);
        Task UpdateAsync(KullaniciDTO dto);
        Task DeleteAsync(int id);
        
        // Özel metodlar
        Task<KullaniciDTO> GetByEmailAsync(string email);
        Task<bool> IsEmailExistsAsync(string email);
        Task<List<KullaniciDTO>> GetByRolIdAsync(int rolId);
        Task<bool> ValidateCredentialsAsync(string email, string password);
    }
} 