using Hangfire;

namespace Hangfire_POC.Services
{
    public interface IHangfireService
    {
        public void DoWork();
        void EnqueueWork();
        void ScheduleWork(TimeSpan delay);
        void AddOrUpdateRecurringJob(string jobId, string cronExpression);
    }
    public class HangfireService : IHangfireService
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireService(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public void DoWork()
        {
            Console.WriteLine($"Background job executed at {DateTime.Now}");
            // Add your real business logic here
        }

        // Fire-and-forget
        public void EnqueueWork()
        {
            _backgroundJobClient.Enqueue(() => DoWork());
        }

        // Delayed job
        public void ScheduleWork(TimeSpan delay)
        {
            _backgroundJobClient.Schedule(() => DoWork(), delay);
        }

        // Recurring job
        public void AddOrUpdateRecurringJob(string jobId, string cronExpression)
        {
            RecurringJob.AddOrUpdate(jobId, () => DoWork(), cronExpression);
        }
    }
}
