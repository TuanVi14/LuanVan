namespace QuanLyTaiChinhCaNhan.BackgroundJobs;

public class AICleanupJob
{
    private readonly ILogger<AICleanupJob> _logger;

    public AICleanupJob(ILogger<AICleanupJob> logger)
    {
        _logger = logger;
    }

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("AI cleanup job skipped: database cleanup function is not wired yet.");
        return Task.CompletedTask;
    }
}
