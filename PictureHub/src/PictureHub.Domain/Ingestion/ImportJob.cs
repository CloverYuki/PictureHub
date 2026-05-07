namespace PictureHub.Domain.Ingestion;

public sealed class ImportJob
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Source { get; init; } = string.Empty;

    public CrawlMode Mode { get; init; }

    public string LogicalOperator { get; init; } = "AND";

    public string ParametersJson { get; init; } = "{}";

    public ImportJobStatus Status { get; private set; } = ImportJobStatus.Pending;

    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public DateTime? StartedAtUtc { get; private set; }

    public DateTime? CompletedAtUtc { get; private set; }

    public string? LastError { get; private set; }

    public void MarkRunning(DateTime startedAtUtc)
    {
        Status = ImportJobStatus.Running;
        StartedAtUtc = startedAtUtc;
        LastError = null;
    }

    public void MarkCompleted(DateTime completedAtUtc)
    {
        Status = ImportJobStatus.Completed;
        CompletedAtUtc = completedAtUtc;
        LastError = null;
    }

    public void MarkFailed(DateTime completedAtUtc, string errorMessage)
    {
        Status = ImportJobStatus.Failed;
        CompletedAtUtc = completedAtUtc;
        LastError = errorMessage;
    }
}
