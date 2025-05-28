using System.Linq.Expressions;

namespace PharmaCollectV1.Core.Interfaces
{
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
        public void Update(T entity);

        /// <summary>
        /// Id'ye göre getir
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T GetById(int id);

        public T GetByIdwithIncludes(int id);

        /// <summary>
        /// Silineni id'ye göre getir
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T GetDeletedById(int id);

        /// <summary>
        /// Türe göre silme (gerçekten silme değil durumunu silindi yapacak)
        /// </summary>
        /// <param name="entity"></param>
        public void Delete(T entity);

        /// <summary>
        /// Türe göre silme (gerçekten silecek)
        /// </summary>
        /// <param name="entity"></param>
        public void Remove(T entity);

        /// <summary>
        /// hepsini getirme
        /// </summary>
        /// <returns></returns>
        public IQueryable<T> GetAll();

        /// <summary>
        /// Silinenlerin hepsini getir 
        /// </summary>
        /// <returns></returns>
        public IQueryable<T> GetAllDeleted();

        /// <summary>
        /// Kritere göre arama
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public IQueryable<T> Search(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Getirilmek istenen nesnelerin bütün navigationlarıyla beraber getirilmesi
        /// </summary>
        /// <returns></returns>
        public IQueryable<T> GetAllWithIncludes();

        /// <summary>
        /// Hangilerini include edeceğini parametre olarak biz verelim
        /// </summary>
        /// <returns></returns>
        public IQueryable<T> GetAllWithSelectedIncludes(params string[] navigationProperties);

        /// <summary>
        /// Id 2si verilen  silineni geri getir. (soft delete olduysa)
        /// </summary>
        /// <param name="entity"></param>
        public void RecoverDeleted(T entity);
    }
} 