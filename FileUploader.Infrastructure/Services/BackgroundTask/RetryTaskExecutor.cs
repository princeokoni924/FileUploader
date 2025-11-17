//using Hangfire;

//namespace FileUploader.Infrastructure.Services.BackgroundTask
//{
//    public class RetryTaskExecutor
//    {
//        private readonly Action _action;

//        public RetryTaskExecutor(Action action)
//        {
//            _action = action;
//        }

//        [AutomaticRetry(Attempts = 5)]
//        public void Execute()
//        {
//            _action();
//        }
//    }

//}
