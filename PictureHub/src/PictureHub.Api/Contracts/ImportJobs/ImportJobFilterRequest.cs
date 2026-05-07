using System.ComponentModel.DataAnnotations;

namespace PictureHub.Api.Contracts.ImportJobs;

public sealed class ImportJobFilterRequest
{
    [Required]
    public string Field { get; init; } = string.Empty;

    [Required]
    public string Operator { get; init; } = string.Empty;

    [Required]
    public string Value { get; init; } = string.Empty;
}
