using System;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace az_schedule_fn;

public class TimerScheduler
{
    private readonly ILogger _logger;

    public TimerScheduler(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<TimerScheduler>();
    }

    [Function("TimerScheduler")]
    public void Run([TimerTrigger("0 */15 10-11 * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);
        
        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }
}