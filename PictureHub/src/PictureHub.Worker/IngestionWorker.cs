using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PictureHub.Worker;

public sealed class IngestionWorker(ILogger<IngestionWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("PictureHub worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogDebug("Worker heartbeat at {TimestampUtc}.", DateTime.UtcNow);
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
