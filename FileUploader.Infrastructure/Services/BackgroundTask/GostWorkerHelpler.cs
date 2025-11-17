using FileUploader.Core.Contract;
using FileUploader.Core.Entities;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.States;
using Hangfire.Storage;
using Microsoft.Extensions.Logging;

namespace FileUploader.Infrastructure.Services.BackgroundTask
{
    public class GostWorkerHelpler (ILogger<GostWorkerHelpler> _log,
        ITaskLogRespository _task)
        : JobFilterAttribute, IServerFilter, IApplyStateFilter
    {
        public void OnPerformed(PerformedContext context)
        {
            var log = new TaskLog
            {
                TaskId = context.BackgroundJob.Id,
                TaskName = $"{context.BackgroundJob.Job.Type.Name}, {context.BackgroundJob.Job.Method.Name}",
                Status = "Task completed",
                CreatedAt = DateTime.Now,
            };
            _log.LogInformation("Task finished" + context.BackgroundJob.Id);
            _task.AddLogAsync(log);
           
        }

        public void OnPerforming(PerformingContext context)
        {
           
            var log = new TaskLog
            {
                
                TaskId = context.BackgroundJob.Id,
                TaskName = $"{context.BackgroundJob.Job.Type.Name}," +
               $"{context.BackgroundJob.Job.Method.Name}",
                Status = "Starting",
                // CreatedAt = DateTime.Now
                CreatedAt = DateTime.UtcNow
            };
            string message = $"Starting job: {log.TaskId} ({log.TaskName})";
            _log.LogInformation(message);
            _task.AddLogAsync(log);
            
        }

        public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
           if(context.NewState is FailedState failed)
           {
                var log = new TaskLog
                {
                  TaskId = context.BackgroundJob.Id,
                  TaskName = $"{context.BackgroundJob.Job.Type.Name}. {context.BackgroundJob.Job.Method.Name}",
                  Status = "Fail.",
                  ErrMessage = failed.Exception.Message,
                  CreatedAt = DateTime.UtcNow
                };
                _log.LogInformation($"Task: {context.BackgroundJob.Id} faile: {failed.Exception.Message}");
                _task.AddLogAsync(log);
           }
        }

        public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            _log.LogInformation("{JobId} existed state {StateName} at {Time}",
                context.BackgroundJob.Id,
                context.OldStateName,
                DateTime.Now
                );
        }
    }
}
