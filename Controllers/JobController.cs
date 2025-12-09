using Hangfire;
using Hangfire_POC.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly IHangfireService _hangfireService;

    public JobController(IHangfireService hangfireService)
    {
        _hangfireService = hangfireService;
    }

    [HttpGet("fire-and-forget")]
    public IActionResult FireAndForget()
    {
        _hangfireService.EnqueueWork();
        return Ok("Job enqueued");
    }

    [HttpGet("delayed")]
    public IActionResult Delayed()
    {
        int minutesDelay = 1;
        _hangfireService.ScheduleWork(TimeSpan.FromMinutes(minutesDelay));
        return Ok($"Job scheduled {minutesDelay} minutes later");
    }

    [HttpGet("recurring")]
    public IActionResult Recurring()
    {
        _hangfireService.AddOrUpdateRecurringJob("my-daily-job", Cron.Minutely());
        return Ok("Recurring job scheduled");
    }
}
