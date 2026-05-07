namespace PictureHub.Api.Contracts.Common;

public sealed class ApiCollectionResponse<T>
{
    public required IReadOnlyList<T> Data { get; init; }

    public required PaginationMeta Meta { get; init; }
}
