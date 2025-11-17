//using FileUploader.Core.Contract;
//using FileUploader.Core.Dtos.BulkfilesDto;
//using Hangfire;

//namespace FileUploader.Infrastructure.Services.BackgroundTask
//{
//    public class TaskService : ITaskService
//    {
//        private readonly IFileService _fileService;

//        public TaskService(IFileService fileService)
//        {
//            _fileService = fileService;
//        }

        
//        //  PROCESS FILE 
     
//        //public async Task ProcessFileAsync(UploadBulkDto files)
//        //{
//        //    await _fileService.UploadMultipleFileAsync(files);
//        //}


       
//        //  FIRE AND FORGET
        
//        public void FireAndForgetTask()
//        {
//            BackgroundJob.Enqueue(() => Console.WriteLine("Fire and forget executed"));
//        }

//        public void FireAndForgetTask(Action action)
//        {
//            BackgroundJob.Enqueue(() => action());
//        }

//        public void FireAndForgetTask<T>(Action<T> action, T parameter)
//        {
//            BackgroundJob.Enqueue(() => action(parameter));
//        }


       
//        //  DELAYED TASK
        
//        public void DelayTask(Action action, TimeSpan delay)
//        {
//            BackgroundJob.Schedule(() => action(), delay);
//        }


       
//        //  CONTINUATION TASK
       
//        public void ContinueTask(Action action, string jobId)
//        {
//            BackgroundJob.ContinueJobWith(jobId, () => action());
//        }


        
//        //  RECURRING TASK
     
//        public void ReccuringTask(Action action, string cronExpression)
//        {
//            RecurringJob.AddOrUpdate(
//                Guid.NewGuid().ToString(),
//                () => action(),
//                cronExpression);
//        }


        
//        //  SCHEDULE TASK (Run at a specific DateTime)
       
//        public void ScheduleTask(Action action, DateTime scheduledTime)
//        {
//            var delay = scheduledTime - DateTime.Now;

//            if (delay < TimeSpan.Zero)
//                delay = TimeSpan.Zero;

//            BackgroundJob.Schedule(() => action(), delay);
//        }


       
//        //  FIRE AND FORGET WITH RETRY
       
//        public void FireAndForgetTaskWithRetry(Action action, int retryCount)
//        {
//            var executor = new RetryTaskExecutor(action);

//            BackgroundJob.Enqueue(() => executor.Execute());
//        }





//        //  GET TASK STATUS

//        public string GetTaskStatus(string jobId)
//        {
//            var monitoringApi = JobStorage.Current.GetMonitoringApi();

//            var job = monitoringApi.JobDetails(jobId);

//            if (job == null)
//                return "Job not found";

//            return job.History.First().StateName;
//        }


        
//        //  BATCH TASKS (Run in sequence)
        
//        public void BatchTasks(IEnumerable<Action> tasks)
//        {
//            string? parentJobId = null;

//            foreach (var task in tasks)
//            {
//                if (parentJobId == null)
//                {
//                    // First task
//                    parentJobId = BackgroundJob.Enqueue(() => task());
//                }
//                else
//                {
//                    // Chain continuation jobs
//                    parentJobId = BackgroundJob.ContinueJobWith(parentJobId, () => task());
//                }
//            }
//        }
//    }
//}
