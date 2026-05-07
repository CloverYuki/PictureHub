namespace PictureHub.Api.Contracts.Common;

public sealed class ApiResponse<T>
{
    public required T Data { get; init; }
}
