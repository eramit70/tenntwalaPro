using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using APSRA.Shared;
using System.Collections.Generic;
using System.Diagnostics;

namespace APSRA.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        protected string TraceId => Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        protected Guid UserCompanyId 
        {
            get
            {
                var claim = User.FindFirst("CompanyId")?.Value;
                return Guid.TryParse(claim, out var guid) ? guid : Guid.Empty;
            }
        }

        protected IActionResult SuccessResponse<T>(T data, string message = "Success", int statusCode = StatusCodes.Status200OK)
        {
            var response = new ApiResponse<T>
            {
                Success = true,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                TraceId = TraceId
            };
            return StatusCode(statusCode, response);
        }

        protected IActionResult CreatedResponse<T>(T data, string message = "Created Successfully")
        {
            return SuccessResponse(data, message, StatusCodes.Status201Created);
        }

        protected IActionResult ErrorResponse(string message, List<ApiError> errors = null, int statusCode = StatusCodes.Status400BadRequest)
        {
            var response = new ApiResponse<object>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Errors = errors ?? new List<ApiError>(),
                TraceId = TraceId
            };
            return StatusCode(statusCode, response);
        }

        protected IActionResult NotFoundResponse(string message = "Resource not found")
        {
            return ErrorResponse(message, null, StatusCodes.Status404NotFound);
        }
    }
}
