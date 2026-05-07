namespace PictureHub.Domain.Sources;

public sealed class CrawlCursor
{
    public string? CursorValue { get; init; }

    public int? PageNumber { get; init; }
}
