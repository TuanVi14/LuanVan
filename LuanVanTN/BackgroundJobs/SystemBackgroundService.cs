namespace QuanLyTaiChinhCaNhan.BackgroundJobs;

public class SystemBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SystemBackgroundService> _logger;

    public SystemBackgroundService(IServiceScopeFactory scopeFactory, ILogger<SystemBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunJobsAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunJobsAsync(stoppingToken);
        }
    }

    private async Task RunJobsAsync(CancellationToken cancellationToken)
    {
        await RunJobAsync<RecurringTransactionJob>("recurring transactions", (job, token) => job.ExecuteAsync(token), cancellationToken);
        await RunJobAsync<DebtNotificationJob>("debt notifications", (job, token) => job.ExecuteAsync(token), cancellationToken);
    }

    private async Task RunJobAsync<TJob>(string jobName, Func<TJob, CancellationToken, Task> run, CancellationToken cancellationToken)
        where TJob : notnull
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var job = scope.ServiceProvider.GetRequiredService<TJob>();
            await run(job, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "System background job {JobName} failed.", jobName);
        }
    }
}
