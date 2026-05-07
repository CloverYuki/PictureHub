using PictureHub.Api.Contracts.Common;
using PictureHub.Api.Contracts.ImportJobs;

namespace PictureHub.Api.Services;

public interface IImportJobApiStore
{
    ApiCollectionResponse<ImportJobSummaryResponse> GetImportJobs(int page, int perPage);

    ImportJobDetailResponse? GetImportJob(Guid id);

    ImportJobDetailResponse CreateImportJob(CreateImportJobRequest request);

    ImportJobDetailResponse? RetryImportJob(Guid id);
}

public sealed class ImportJobApiStore : IImportJobApiStore
{
    private readonly Lock _syncRoot = new();
    private readonly List<ImportJobState> _jobs =
    [
        new ImportJobState
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Source = "pixiv",
            EntryMode = "tag",
            LogicalOperator = "AND",
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-15),
            Filters =
            [
                new ImportJobFilterState
                {
                    Field = "tag",
                    Operator = "eq",
                    Value = "hatsune_miku"
                }
            ]
        }
    ];

    public ApiCollectionResponse<ImportJobSummaryResponse> GetImportJobs(int page, int perPage)
    {
        lock (_syncRoot)
        {
            var normalizedPage = page < 1 ? 1 : page;
            var normalizedPerPage = perPage < 1 ? 20 : perPage;
            var total = _jobs.Count;
            var items = _jobs
                .OrderByDescending(job => job.CreatedAtUtc)
                .Skip((normalizedPage - 1) * normalizedPerPage)
                .Take(normalizedPerPage)
                .Select(MapSummary)
                .ToArray();

            return new ApiCollectionResponse<ImportJobSummaryResponse>
            {
                Data = items,
                Meta = new PaginationMeta
                {
                    Total = total,
                    Page = normalizedPage,
                    PerPage = normalizedPerPage,
                    TotalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)normalizedPerPage)
                }
            };
        }
    }

    public ImportJobDetailResponse? GetImportJob(Guid id)
    {
        lock (_syncRoot)
        {
            var job = _jobs.FirstOrDefault(item => item.Id == id);
            return job is null ? null : MapDetail(job);
        }
    }

    public ImportJobDetailResponse CreateImportJob(CreateImportJobRequest request)
    {
        var createdAtUtc = DateTime.UtcNow;
        var job = new ImportJobState
        {
            Id = Guid.NewGuid(),
            Source = request.Source,
            EntryMode = request.EntryMode,
            LogicalOperator = request.LogicalOperator,
            Status = "Pending",
            CreatedAtUtc = createdAtUtc,
            Filters = request.Filters
                .Select(filter => new ImportJobFilterState
                {
                    Field = filter.Field,
                    Operator = filter.Operator,
                    Value = filter.Value
                })
                .ToList()
        };

        lock (_syncRoot)
        {
            _jobs.Add(job);
        }

        return MapDetail(job);
    }

    public ImportJobDetailResponse? RetryImportJob(Guid id)
    {
        lock (_syncRoot)
        {
            var job = _jobs.FirstOrDefault(item => item.Id == id);
            if (job is null)
            {
                return null;
            }

            job.Status = "Pending";
            job.StartedAtUtc = null;
            job.CompletedAtUtc = null;
            job.LastError = null;

            return MapDetail(job);
        }
    }

    private static ImportJobSummaryResponse MapSummary(ImportJobState state)
    {
        return new ImportJobSummaryResponse
        {
            Id = state.Id,
            Source = state.Source,
            EntryMode = state.EntryMode,
            LogicalOperator = state.LogicalOperator,
            Status = state.Status,
            CreatedAtUtc = state.CreatedAtUtc
        };
    }

    private static ImportJobDetailResponse MapDetail(ImportJobState state)
    {
        return new ImportJobDetailResponse
        {
            Id = state.Id,
            Source = state.Source,
            EntryMode = state.EntryMode,
            LogicalOperator = state.LogicalOperator,
            Status = state.Status,
            CreatedAtUtc = state.CreatedAtUtc,
            StartedAtUtc = state.StartedAtUtc,
            CompletedAtUtc = state.CompletedAtUtc,
            LastError = state.LastError,
            Filters = state.Filters.Select(filter => new ImportJobFilterResponse
            {
                Field = filter.Field,
                Operator = filter.Operator,
                Value = filter.Value
            }).ToArray()
        };
    }

    private sealed class ImportJobState
    {
        public Guid Id { get; init; }

        public string Source { get; init; } = string.Empty;

        public string EntryMode { get; init; } = string.Empty;

        public string LogicalOperator { get; init; } = "AND";

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAtUtc { get; init; }

        public DateTime? StartedAtUtc { get; set; }

        public DateTime? CompletedAtUtc { get; set; }

        public string? LastError { get; set; }

        public List<ImportJobFilterState> Filters { get; init; } = [];
    }

    private sealed class ImportJobFilterState
    {
        public string Field { get; init; } = string.Empty;

        public string Operator { get; init; } = string.Empty;

        public string Value { get; init; } = string.Empty;
    }
}
