namespace PictureHub.Api.Contracts.Common;

public sealed class PaginationMeta
{
    public required int Total { get; init; }

    public required int Page { get; init; }

    public required int PerPage { get; init; }

    public required int TotalPages { get; init; }
}
