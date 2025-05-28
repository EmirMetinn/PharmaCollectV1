using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IKullaniciRepository : IRepository<Kullanici>
    {
        Task<Kullanici?> GetByEmailAsync(string email);
        Task<bool> IsEmailExistsAsync(string email);
        Task<List<Kullanici>> GetByRolIdAsync(int rolId);
    }
} 