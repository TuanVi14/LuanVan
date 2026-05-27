namespace QuanLyTaiChinhCaNhan.BackgroundJobs;

public class EmbeddingJob
{
    private readonly ILogger<EmbeddingJob> _logger;

    public EmbeddingJob(ILogger<EmbeddingJob> logger)
    {
        _logger = logger;
    }

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Embedding job skeleton executed. Configure embedding provider before enabling vector generation.");
        return Task.CompletedTask;
    }
}
