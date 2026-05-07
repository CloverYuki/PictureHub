using System.ComponentModel.DataAnnotations;

namespace PictureHub.Api.Contracts.ImportJobs;

public sealed class CreateImportJobRequest
{
    [Required]
    public string Source { get; init; } = string.Empty;

    [Required]
    public string EntryMode { get; init; } = string.Empty;

    [Required]
    public string LogicalOperator { get; init; } = "AND";

    public IReadOnlyList<ImportJobFilterRequest> Filters { get; init; } = [];
}
