namespace PictureHub.Api.Contracts.System;

public sealed class SystemPingResponse
{
    public required string Service { get; init; }

    public required string Status { get; init; }

    public required DateTime TimestampUtc { get; init; }
}
