using System.Linq.Expressions;

namespace Superstore.Models
{
    public interface IRepository< T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAllAsyncIncluding( Expression<Func<T, object>> includeProperty);
        Task<T> GetByIdAsync(int id, QueryOptions<T> options);
        Task<T>GetAsync(Expression<Func<T,bool>> predicate);
        
      
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
       
        Task DeleteAsync(T entity);

    }
}
