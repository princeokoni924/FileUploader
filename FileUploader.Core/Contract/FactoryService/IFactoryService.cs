namespace FileUploader.Core.Contract.FactoryService
{
    public interface IFactoryService
    {
        /// <summary>
        /// fetch repository service
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IRepository<T> GetRepositoryService<T>() where T : class, IEntity, new();
    }
}
