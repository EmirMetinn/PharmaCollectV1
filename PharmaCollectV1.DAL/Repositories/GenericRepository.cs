using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.Core.Entities.Enums;
using PharmaCollectV1.DAL.Context;
using PharmaCollectV1.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly PharmaCollectDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(PharmaCollectDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async void Add(T entity)
    {
        entity.CreatedDate = DateTime.Now;
        entity.Status = DataStatus.Created;
        _dbSet.Add(entity);
    }

    public async void Update(T entity)
    {
        entity.UpdatedDate = DateTime.Now;
        entity.Status = DataStatus.Updated;
        _dbSet.Update(entity);
    }

    public async void Delete(T entity) // Soft delete
    {
        entity.DeletedDate = DateTime.Now;
        entity.Status = DataStatus.Deleted;
        _dbSet.Update(entity);
    }

    public async void Remove(T entity) // Hard delete
    {
        _dbSet.Remove(entity);
    }

    public async Task<T> GetById(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Id == id && x.Status != DataStatus.Deleted);
    }

    public Task<T> GetDeletedById(int id)
    {
        return _dbSet.FirstOrDefaultAsync(x => x.Id == id && x.Status == DataStatus.Deleted);
    }

    public async Task<IQueryable<T>> GetAll()
    {
        return _dbSet.Where(x => x.Status != DataStatus.Deleted).AsQueryable();
    }

    public async Task<IQueryable<T>> GetAllDeleted()
    {
        return _dbSet.Where(x => x.Status == DataStatus.Deleted).AsQueryable();
    }

    public async Task<IQueryable<T>> Search(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.Where(predicate);
    }

    public async Task<IQueryable<T>> GetAllWithIncludes()
    {
        // Önce silinmemiş kayıtları filtrele
        var query = _dbSet.Where(x => x.Status != DataStatus.Deleted).AsQueryable();
        
        // Tüm navigasyon özelliklerini otomatik olarak dahil et
        var entityType = _context.Model.FindEntityType(typeof(T));
        if (entityType != null)
        {
            var navigations = entityType.GetNavigations();
            foreach (var navigation in navigations)
            {
                query = query.Include(navigation.Name);
            }
        }
        
        return query;
    }

    public async void RecoverDeleted(T entity)
    {
        entity.DeletedDate = null;
        entity.Status = DataStatus.Updated;
        Update(entity);
    }
}

