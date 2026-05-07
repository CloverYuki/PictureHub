namespace PictureHub.Domain.Sources;

public interface ISourceProvider
{
    string SourceKey { get; }

    bool Supports(string source, string logicalOperator);

    Task<CrawlPlan> BuildPlanAsync(CrawlRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<RemoteWork>> FetchWorksAsync(CrawlCursor cursor, CancellationToken cancellationToken);

    Task<RemoteWorkDetail> FetchWorkDetailAsync(string remoteWorkId, CancellationToken cancellationToken);

    Task<Stream> DownloadImageAsync(RemoteImage image, CancellationToken cancellationToken);
}
