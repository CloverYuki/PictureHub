using Microsoft.AspNetCore.Mvc;
using PictureHub.Api.Contracts.Common;
using PictureHub.Api.Contracts.ImportJobs;
using PictureHub.Api.Services;

namespace PictureHub.Api.Controllers;

[ApiController]
[Route("api/v1/import-jobs")]
public sealed class ImportJobsController(IImportJobApiStore store) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<ImportJobSummaryResponse>), StatusCodes.Status200OK)]
    public ActionResult<ApiCollectionResponse<ImportJobSummaryResponse>> GetImportJobs(
        [FromQuery] int page = 1,
        [FromQuery] int perPage = 20)
    {
        var response = store.GetImportJobs(page, perPage);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ImportJobDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<ImportJobDetailResponse>> GetImportJob(Guid id)
    {
        var job = store.GetImportJob(id);
        if (job is null)
        {
            return NotFound(ApiErrors.NotFound("import_job_not_found", $"Import job '{id}' was not found."));
        }

        return Ok(new ApiResponse<ImportJobDetailResponse> { Data = job });
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ImportJobDetailResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<ImportJobDetailResponse>> CreateImportJob([FromBody] CreateImportJobRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiErrors.ValidationFailed());
        }

        var createdJob = store.CreateImportJob(request);
        return CreatedAtAction(
            nameof(GetImportJob),
            new { id = createdJob.Id },
            new ApiResponse<ImportJobDetailResponse> { Data = createdJob });
    }

    [HttpPost("{id:guid}/retry")]
    [ProducesResponseType(typeof(ApiResponse<ImportJobDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<ImportJobDetailResponse>> RetryImportJob(Guid id)
    {
        var job = store.RetryImportJob(id);
        if (job is null)
        {
            return NotFound(ApiErrors.NotFound("import_job_not_found", $"Import job '{id}' was not found."));
        }

        return Ok(new ApiResponse<ImportJobDetailResponse> { Data = job });
    }
}
