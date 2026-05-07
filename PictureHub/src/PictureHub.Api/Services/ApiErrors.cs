using PictureHub.Api.Contracts.Common;

namespace PictureHub.Api.Services;

internal static class ApiErrors
{
    public static ApiErrorResponse NotFound(string code, string message)
    {
        return new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = code,
                Message = message
            }
        };
    }

    public static ApiErrorResponse ValidationFailed()
    {
        return new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = "validation_error",
                Message = "Request validation failed."
            }
        };
    }
}
