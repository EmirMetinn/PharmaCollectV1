using System.Linq.Expressions;

public interface IRepository<T> where T : class
{

    /// <summary>
    /// Türe göre ekleme
    /// </summary>
    /// <param name="entity"></param>
    public void Add(T entity);


    /// <summary>
    /// Türe göre güncelleme
    /// </summary>
    /// <param name="entity"></param>
    public  void Update(T entity);


    /// <summary>
    /// Id'ye göre getir
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public  Task<T> GetById(int id);




    /// <summary>
    /// Silineni id'ye göre getir
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task<T> GetDeletedById(int id);


    /// <summary>
    /// Türe göre silme (gerçekten silme değil durumunu silindi yapacak)
    /// </summary>
    /// <param name="entity"></param>
    public void Delete(T entity);

    /// <summary>
    /// ID'ye göre silme (gerçekten silme değil durumunu silindi yapacak)
    /// </summary>
    /// <param name="id"></param>
    public Task DeleteAsync(int id);

    /// <summary>
    /// Türe göre silme (gerçekten silecek)
    /// </summary>
    /// <param name="entity"></param>
    public void Remove(T entity);


    /// <summary>
    /// hepsini getirme
    /// </summary>
    /// <returns></returns>
    public Task<List<T>> GetAll();

    /// <summary>
    /// Silinenlerin hepsini getir 
    /// </summary>
    /// <returns></returns>
    public Task<List<T>> GetAllDeleted();

    /// <summary>
    /// Kritere göre arama
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public Task<List<T>> Search(Expression<Func<T, bool>> predicate);


    /// <summary>
    /// Getirilmek istenen nesnelerin bütün navigationlarıyla beraber getirilmesi
    /// </summary>
    /// <returns></returns>
    public Task<List<T>> GetAllWithIncludes();

    /// <summary>
    /// Id'ye göre getir (Include ile)
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task<T> GetByIdWithIncludes(int id);




    /// <summary>
    /// Id 2si verilen  silineni geri getir. (soft delete olduysa)
    /// </summary>
    /// <param name="entity"></param>
    public void RecoverDeleted(T entity);
    public IQueryable<T> GetQueryable();

}