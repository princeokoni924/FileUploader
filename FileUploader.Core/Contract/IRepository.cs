using System.Linq.Expressions;

namespace FileUploader.Core.Contract
{
    public interface IRepository<T> where T : class, IEntity, new()
    {
        IEnumerable<T> GetAll(Expression<Func<T, bool>>filter=null!);
        T GetById(Expression<Func<T, bool>> filter);
        Task AddMultipleFileAsync(IEnumerable<T> entities);
        Task<T>AddAsync(T entity);
       Task<T> UpdateAsync(T entity);
        Task<T> DeleteAsync(T entity);
        Task SaveChangesToDatabaseAsync();
    }
}
