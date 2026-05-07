namespace PictureHub.Domain.Sources;

public sealed class RemoteWork
{
    public required string RemoteWorkId { get; init; }

    public string? Title { get; init; }

    public string? ArtistExternalId { get; init; }
}
