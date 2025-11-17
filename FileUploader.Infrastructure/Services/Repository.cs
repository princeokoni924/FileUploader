using FileUploader.Core.Contract;
using FileUploader.Infrastructure.Persistence;
using System.Linq.Expressions;
namespace FileUploader.Infrastructure.Services
{
    public class Repository<T> (DataPersistenceDbContxt db): IRepository<T> where T : class, IEntity, new()
    {
        private readonly DataPersistenceDbContxt _dbContxt = db;
        public async Task<T> AddAsync(T entity)
        {
            await _dbContxt.Set<T>().AddAsync(entity);
            //await _dbContxt.SaveChangesAsync();
            return entity;
           
        }

        public async Task AddMultipleFileAsync(IEnumerable<T> entities)
        {
            await _dbContxt.Set<T>().AddRangeAsync(entities);
            //await _dbContxt.SaveChangesAsync();
        }

        public async Task<T> DeleteAsync(T entity)
        {
           _dbContxt.Set<T>().Remove(entity);
            await _dbContxt.SaveChangesAsync();
            return entity;
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null!)
        {
            return filter == null? 
                 _dbContxt.Set<T>()
                 .ToList():
                 _dbContxt.Set<T>().Where(filter).ToList();
        }

        public T GetById(Expression<Func<T, bool>> filter)
        {

            var query = _dbContxt.Set<T>().SingleOrDefault(filter!);
            if(query != null)
                return query;
            return null!;
        }

        public async Task SaveChangesToDatabaseAsync()
        {
            await _dbContxt.SaveChangesAsync();
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbContxt.Set<T>().Update(entity);
           await _dbContxt.SaveChangesAsync();
            return entity;
        }
    }
}
