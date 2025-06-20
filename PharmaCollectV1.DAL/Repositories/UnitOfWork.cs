using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PharmaCollectDbContext _context;
        private readonly Dictionary<string, dynamic> _repositories = new();

        public PharmaCollectDbContext Context => _context;

        public UnitOfWork(PharmaCollectDbContext context)
        {
            _context = context;
        }

        public IRepository<T> GetRepository<T>() where T : BaseEntity
        {
            var type = typeof(T).Name;
            var repositoryCreated = _repositories.ContainsKey(type);

            if (!repositoryCreated)
            {
                var newrepostiry = new GenericRepository<T>(_context);
                _repositories.Add(type, newrepostiry);
            }

            return _repositories[type];
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
