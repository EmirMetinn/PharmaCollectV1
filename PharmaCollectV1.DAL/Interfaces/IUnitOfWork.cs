using System;
using System.Threading.Tasks;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.DAL.Interfaces
{
    internal interface IUnitOfWork: IDisposable 
    {
        IRepository<T> GetRepository<T>() where T : BaseEntity;
        Task<int> SaveAsync();
        IOdemeGecmisiRepository OdemeGecmisiRepository { get; }
    }
}


