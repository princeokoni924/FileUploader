using FileUploader.Core.Contract;
using FileUploader.Core.Contract.FactoryService;
using FileUploader.Core.Entities;

namespace FileUploader.Infrastructure.Services
{
    public class TaskLogRepository(IFactoryService _factorySet) : ITaskLogRespository
    {
        public  async Task AddLogAsync(TaskLog log)
        {
            var logService = _factorySet.GetRepositoryService<TaskLog>();
             await logService. SaveChangesToDatabaseAsync();
        }

        
    }
}
