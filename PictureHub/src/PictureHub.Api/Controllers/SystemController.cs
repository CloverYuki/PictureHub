using Microsoft.AspNetCore.Mvc;
using PictureHub.Api.Contracts.Common;
using PictureHub.Api.Contracts.System;

namespace PictureHub.Api.Controllers;

[ApiController]
[Route("api/v1/system")]
public sealed class SystemController : ControllerBase
{
    [HttpGet("ping")]
    [ProducesResponseType(typeof(ApiResponse<SystemPingResponse>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<SystemPingResponse>> Ping()
    {
        return Ok(new ApiResponse<SystemPingResponse>
        {
            Data = new SystemPingResponse
            {
                Service = "PictureHub.Api",
                Status = "ok",
                TimestampUtc = DateTime.UtcNow
            }
        });
    }
}
