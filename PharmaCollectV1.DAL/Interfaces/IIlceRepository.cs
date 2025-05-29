using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IIlceRepository : IRepository<Ilce>
    {
        Task<IEnumerable<Ilce>> GetIlcelerByIlIdAsync(int ilId);
        Task<IEnumerable<Ilce>> GetYakinIlcelerAsync(int ilceId);
        Task<IEnumerable<Eczane>> GetEczanelerByIlceIdAsync(int ilceId);
        Task<IEnumerable<Ilce>> GetAllWithIlAsync();
    }
} 