namespace QuanLyTaiChinhCaNhan.BackgroundJobs;

public class NewsCrawlerJob
{
    private readonly ILogger<NewsCrawlerJob> _logger;

    public NewsCrawlerJob(ILogger<NewsCrawlerJob> logger)
    {
        _logger = logger;
    }

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("News crawler skeleton executed. Configure sources/API keys before enabling real crawling.");
        return Task.CompletedTask;
    }
}
