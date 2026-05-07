using PictureHub.Domain.Sources;

namespace PictureHub.Infrastructure.Sources;

internal sealed class NullSourceProvider : ISourceProvider
{
    public string SourceKey => "placeholder";

    public bool Supports(string source, string logicalOperator)
    {
        return string.Equals(source, SourceKey, StringComparison.OrdinalIgnoreCase);
    }

    public Task<CrawlPlan> BuildPlanAsync(CrawlRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CrawlPlan
        {
            Description = "Placeholder provider for the initial project scaffold."
        });
    }

    public Task<IReadOnlyList<RemoteWork>> FetchWorksAsync(CrawlCursor cursor, CancellationToken cancellationToken)
    {
        IReadOnlyList<RemoteWork> works = [];
        return Task.FromResult(works);
    }

    public Task<RemoteWorkDetail> FetchWorkDetailAsync(string remoteWorkId, CancellationToken cancellationToken)
    {
        return Task.FromResult(new RemoteWorkDetail
        {
            RemoteWorkId = remoteWorkId,
            Images = []
        });
    }

    public Task<Stream> DownloadImageAsync(RemoteImage image, CancellationToken cancellationToken)
    {
        Stream stream = Stream.Null;
        return Task.FromResult(stream);
    }
}
