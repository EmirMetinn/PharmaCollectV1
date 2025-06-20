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

    public void Add(T entity)
    {
        entity.CreatedDate = DateTime.Now;
        entity.Status = DataStatus.Created;
        _dbSet.Add(entity);
    }

    public void Update(T entity)
    {
        entity.UpdatedDate = DateTime.Now;
        entity.Status = DataStatus.Updated;
        _dbSet.Update(entity);
    }

    public void Delete(T entity) // Soft delete
    {
        // Bu satır kritik: Aynı ID ile zaten izlenen varsa çıkar
        var trackedEntity = _context.ChangeTracker.Entries<T>()
                                    .FirstOrDefault(e => e.Entity.Id == entity.Id);

        if (trackedEntity != null)
        {
            _context.Entry(trackedEntity.Entity).State = EntityState.Detached;
        }

        entity.DeletedDate = DateTime.Now;
        entity.Status = DataStatus.Deleted;

        _context.Entry(entity).State = EntityState.Modified;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null) return;

        entity.DeletedDate = DateTime.Now;
        entity.Status = DataStatus.Deleted;

        _context.Entry(entity).State = EntityState.Modified;
    }

    public void Remove(T entity) // Hard delete
    {
        _dbSet.Remove(entity);
    }

    public async Task<T> GetById(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Id == id && x.Status != DataStatus.Deleted);
    }

    public async Task<T> GetByIdWithIncludes(int id)
    {
        var query = _dbSet.Where(x => x.Id == id && x.Status != DataStatus.Deleted).AsQueryable();
        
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

        return await query.FirstOrDefaultAsync();
    }

    public Task<T> GetDeletedById(int id)
    {
        return _dbSet.FirstOrDefaultAsync(x => x.Id == id && x.Status == DataStatus.Deleted);
    }


    public async Task<List<T>> GetAll()
    {
        return await _dbSet.Where(x => x.Status != DataStatus.Deleted).ToListAsync();
    }

    public async Task<List<T>> GetAllDeleted()
    {
        return await _dbSet.Where(x => x.Status == DataStatus.Deleted).ToListAsync();
    }

    public async Task<List<T>> Search(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task<List<T>> GetAllWithIncludes()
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



        return await query.ToListAsync();
    }

    public void RecoverDeleted(T entity)
    {
        entity.DeletedDate = null;
        entity.Status = DataStatus.Updated;
        Update(entity);
    }

    public IQueryable<T> GetQueryable()
    {
        return _dbSet.Where(x => x.Status != DataStatus.Deleted).AsQueryable();
    }
}

