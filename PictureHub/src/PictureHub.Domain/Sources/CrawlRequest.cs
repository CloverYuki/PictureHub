using PictureHub.Domain.Ingestion;

namespace PictureHub.Domain.Sources;

public sealed class CrawlRequest
{
    public required string Source { get; init; }

    public required CrawlMode EntryMode { get; init; }

    public string LogicalOperator { get; init; } = "AND";

    public IReadOnlyList<CrawlFilter> Filters { get; init; } = [];
}
