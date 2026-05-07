using Microsoft.AspNetCore.Mvc;
using PictureHub.Api.Contracts.Common;
using PictureHub.Api.Contracts.Works;
using PictureHub.Api.Services;

namespace PictureHub.Api.Controllers;

[ApiController]
[Route("api/v1/works")]
public sealed class WorksController(IWorkApiStore store) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<WorkSummaryResponse>), StatusCodes.Status200OK)]
    public ActionResult<ApiCollectionResponse<WorkSummaryResponse>> GetWorks(
        [FromQuery] int page = 1,
        [FromQuery] int perPage = 20)
    {
        var response = store.GetWorks(page, perPage);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<WorkDetailResponse>> GetWork(Guid id)
    {
        var work = store.GetWork(id);
        if (work is null)
        {
            return NotFound(ApiErrors.NotFound("work_not_found", $"Work '{id}' was not found."));
        }

        return Ok(new ApiResponse<WorkDetailResponse> { Data = work });
    }

    [HttpPatch("{id:guid}/curation")]
    [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<WorkDetailResponse>> UpdateCuration(Guid id, [FromBody] UpdateWorkCurationRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiErrors.ValidationFailed());
        }

        var updatedWork = store.UpdateCuration(id, request);
        if (updatedWork is null)
        {
            return NotFound(ApiErrors.NotFound("work_not_found", $"Work '{id}' was not found."));
        }

        return Ok(new ApiResponse<WorkDetailResponse> { Data = updatedWork });
    }
}
