namespace PictureHub.Api.Contracts.ImportJobs;

public sealed class ImportJobSummaryResponse
{
    public required Guid Id { get; init; }

    public required string Source { get; init; }

    public required string EntryMode { get; init; }

    public required string LogicalOperator { get; init; }

    public required string Status { get; init; }

    public required DateTime CreatedAtUtc { get; init; }
}
