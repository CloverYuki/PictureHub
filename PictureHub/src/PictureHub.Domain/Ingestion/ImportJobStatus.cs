namespace PictureHub.Domain.Ingestion;

public enum ImportJobStatus
{
    Pending = 1,
    Running = 2,
    Completed = 3,
    PartiallyCompleted = 4,
    Failed = 5,
    Cancelled = 6
}
