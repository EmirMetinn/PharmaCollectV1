using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IIhaleIlceRepository : IRepository<IhaleIlce>
    {
        Task<IEnumerable<IhaleIlce>> GetIhaleninIlceleriAsync(int ihaleId);
        Task<IEnumerable<Ihale>> GetIlceninIhaleleriAsync(int ilceId);
        
    }
} 