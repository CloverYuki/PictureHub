namespace PictureHub.Domain.Sources;

public sealed class CrawlFilter
{
    public required string Field { get; init; }

    public required string Operator { get; init; }

    public required string Value { get; init; }
}
