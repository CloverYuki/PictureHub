namespace PictureHub.Domain.Sources;

public sealed class RemoteWorkDetail
{
    public required string RemoteWorkId { get; init; }

    public string? Title { get; init; }

    public string? Description { get; init; }

    public IReadOnlyList<RemoteImage> Images { get; init; } = [];
}
