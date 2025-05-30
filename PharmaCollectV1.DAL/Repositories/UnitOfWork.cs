using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.DAL.UnitOfWork
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly PharmaCollectDbContext _context;

        // Generic repository cache
        private readonly Dictionary<Type, object> _repositories = new();

        // Özel repository örnekleri
        private IOdemeGecmisiRepository _odemeGecmisiRepository;

        public UnitOfWork(PharmaCollectDbContext context)
        {
            _context = context;
        }

        public IRepository<T> GetRepository<T>() where T : BaseEntity
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new GenericRepository<T>(_context);
                _repositories[type] = repositoryInstance;
            }
            return (IRepository<T>)_repositories[type];
        }

        // Özel repository için property
        public IOdemeGecmisiRepository OdemeGecmisiRepository
        {
            get
            {
                return _odemeGecmisiRepository ??= new OdemeGecmisiRepository(_context);
            }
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
