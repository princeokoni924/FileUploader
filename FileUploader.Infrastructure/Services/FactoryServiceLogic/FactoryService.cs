using FileUploader.Core.Contract;
using FileUploader.Core.Contract.FactoryService;
using FileUploader.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace FileUploader.Infrastructure.Services.FactoryServiceLogic
{
    // creates and provides repository objects when needed.
    public class FactoryService(IServiceProvider _serviceProvider) : IFactoryService
    {
        IRepository<T> IFactoryService.GetRepositoryService<T>()
        {
            var contxt = _serviceProvider.GetRequiredService<DataPersistenceDbContxt>();
            return new Repository<T>(contxt);
        }
    }
}
