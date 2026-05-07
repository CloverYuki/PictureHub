namespace PictureHub.Domain.Sources;

public sealed class CrawlPlan
{
    public string? Description { get; init; }

    public IReadOnlyList<CrawlCursor> Cursors { get; init; } = [];
}
