namespace PictureHub.Api.Contracts.ImportJobs;

public sealed class ImportJobFilterResponse
{
    public required string Field { get; init; }

    public required string Operator { get; init; }

    public required string Value { get; init; }
}
