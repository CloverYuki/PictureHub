namespace PictureHub.Domain.Sources;

public sealed class RemoteImage
{
    public required string RemoteId { get; init; }

    public required string OriginalUrl { get; init; }

    public string? PreviewUrl { get; init; }

    public int PageIndex { get; init; }
}
