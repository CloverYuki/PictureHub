using System.ComponentModel.DataAnnotations;

namespace PictureHub.Api.Contracts.Works;

public sealed class UpdateWorkCurationRequest
{
    [Required]
    public string Status { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Notes { get; init; }
}
