namespace PictureHub.Api.Contracts.Works;

public sealed class WorkDetailResponse
{
    public required Guid Id { get; init; }

    public required string Source { get; init; }

    public required string ExternalWorkId { get; init; }

    public required string Title { get; init; }

    public required string ArtistName { get; init; }

    public required string CurationStatus { get; init; }

    public string? Notes { get; init; }

    public required IReadOnlyList<string> Tags { get; init; }

    public required DateTime ImportedAtUtc { get; init; }
}
