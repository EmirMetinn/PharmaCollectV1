using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.Core.Entities.Enums;
using PharmaCollectV1.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

internal class GenericRepository<T> : IRepository<T> where T : BaseEntity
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
        entity.DeletedDate = DateTime.Now;
        entity.Status = DataStatus.Deleted;
        _dbSet.Update(entity);
    }

    public void Remove(T entity) // Hard delete
    {
        _dbSet.Remove(entity);
    }

    public T GetById(int id)
    {
        return _dbSet.FirstOrDefault(x => x.Id == id && x.Status != DataStatus.Deleted);
    }

    public T GetDeletedById(int id)
    {
        return _dbSet.FirstOrDefault(x => x.Id == id && x.Status == DataStatus.Deleted);
    }

    public IQueryable<T> GetAll()
    {
        return _dbSet.Where(x => x.Status != DataStatus.Deleted).AsQueryable();
    }

    public IQueryable<T> GetAllDeleted()
    {
        return _dbSet.Where(x => x.Status == DataStatus.Deleted).AsQueryable();
    }

    public IQueryable<T> Search(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.Where(predicate);
    }

    public IQueryable<T> GetAllWithIncludes()
    {
        var query = _dbSet.AsQueryable();
        var navigations = _context.Model.FindEntityType(typeof(T))?
            .GetNavigations().Select(n => n.Name);

        if (navigations != null)
        {
            foreach (var nav in navigations)
                query = query.Include(nav);
        }

        return query;
    }

    public IQueryable<T> GetAllWithSelectedIncludes(params string[] navigationProperties)
    {
        IQueryable<T> query = _dbSet;
        foreach (var nav in navigationProperties)
            query = query.Include(nav);

        return query;
    }

    public T GetByIdwithIncludes(int id)
    {
        var key = _context.Model.FindEntityType(typeof(T))
            ?.FindPrimaryKey()?.Properties.FirstOrDefault();

        if (key == null) throw new Exception("Primary key bulunamadı.");

        var parameter = Expression.Parameter(typeof(T), "x");
        var predicate = Expression.Lambda<Func<T, bool>>(
            Expression.Equal(Expression.Property(parameter, key.Name), Expression.Constant(id)),
            parameter);

        return GetAllWithIncludes().FirstOrDefault(predicate);
    }

    public void RecoverDeleted(T entity)
    {
        entity.DeletedDate = null;
        entity.Status = DataStatus.Updated;
        Update(entity);
    }
}

