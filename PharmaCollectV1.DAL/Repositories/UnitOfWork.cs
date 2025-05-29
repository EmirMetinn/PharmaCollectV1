using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.DAL.Repositories
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly PharmaCollectDbContext _context;

        public UnitOfWork(PharmaCollectDbContext context )
        {
            _context = context;
        }

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();

        public  IRepository<T> GetRepository<T>() where T : BaseEntity 
        {
            return  new GenericRepository<T>(_context);
        }

    }
}