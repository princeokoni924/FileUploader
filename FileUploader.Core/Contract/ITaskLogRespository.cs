using FileUploader.Core.Entities;

namespace FileUploader.Core.Contract
{
    public interface ITaskLogRespository
    {
        Task AddLogAsync(TaskLog log);
       
    }
}
