using PictureHub.Api.Contracts.Common;
using PictureHub.Api.Contracts.Works;

namespace PictureHub.Api.Services;

public interface IWorkApiStore
{
    ApiCollectionResponse<WorkSummaryResponse> GetWorks(int page, int perPage);

    WorkDetailResponse? GetWork(Guid id);

    WorkDetailResponse? UpdateCuration(Guid id, UpdateWorkCurationRequest request);
}

public sealed class WorkApiStore : IWorkApiStore
{
    private readonly Lock _syncRoot = new();
    private readonly List<WorkState> _works =
    [
        new WorkState
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Source = "pixiv",
            ExternalWorkId = "123456789",
            Title = "Sample Imported Work",
            ArtistName = "Sample Artist",
            CurationStatus = "Pending",
            Notes = "Initial placeholder work for API scaffolding.",
            ImportedAtUtc = DateTime.UtcNow.AddMinutes(-30),
            Tags = ["hatsune_miku", "vocaloid"]
        }
    ];

    public ApiCollectionResponse<WorkSummaryResponse> GetWorks(int page, int perPage)
    {
        lock (_syncRoot)
        {
            var normalizedPage = page < 1 ? 1 : page;
            var normalizedPerPage = perPage < 1 ? 20 : perPage;
            var total = _works.Count;
            var items = _works
                .OrderByDescending(work => work.ImportedAtUtc)
                .Skip((normalizedPage - 1) * normalizedPerPage)
                .Take(normalizedPerPage)
                .Select(MapSummary)
                .ToArray();

            return new ApiCollectionResponse<WorkSummaryResponse>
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

    public WorkDetailResponse? GetWork(Guid id)
    {
        lock (_syncRoot)
        {
            var work = _works.FirstOrDefault(item => item.Id == id);
            return work is null ? null : MapDetail(work);
        }
    }

    public WorkDetailResponse? UpdateCuration(Guid id, UpdateWorkCurationRequest request)
    {
        lock (_syncRoot)
        {
            var work = _works.FirstOrDefault(item => item.Id == id);
            if (work is null)
            {
                return null;
            }

            work.CurationStatus = request.Status;
            work.Notes = request.Notes;

            return MapDetail(work);
        }
    }

    private static WorkSummaryResponse MapSummary(WorkState state)
    {
        return new WorkSummaryResponse
        {
            Id = state.Id,
            Source = state.Source,
            ExternalWorkId = state.ExternalWorkId,
            Title = state.Title,
            ArtistName = state.ArtistName,
            CurationStatus = state.CurationStatus,
            ImportedAtUtc = state.ImportedAtUtc
        };
    }

    private static WorkDetailResponse MapDetail(WorkState state)
    {
        return new WorkDetailResponse
        {
            Id = state.Id,
            Source = state.Source,
            ExternalWorkId = state.ExternalWorkId,
            Title = state.Title,
            ArtistName = state.ArtistName,
            CurationStatus = state.CurationStatus,
            Notes = state.Notes,
            Tags = state.Tags.ToArray(),
            ImportedAtUtc = state.ImportedAtUtc
        };
    }

    private sealed class WorkState
    {
        public Guid Id { get; init; }

        public string Source { get; init; } = string.Empty;

        public string ExternalWorkId { get; init; } = string.Empty;

        public string Title { get; init; } = string.Empty;

        public string ArtistName { get; init; } = string.Empty;

        public string CurationStatus { get; set; } = "Pending";

        public string? Notes { get; set; }

        public DateTime ImportedAtUtc { get; init; }

        public List<string> Tags { get; init; } = [];
    }
}
