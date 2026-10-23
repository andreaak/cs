using Microsoft.AspNetCore.Mvc;
using TestTaskCrossager.Exceptions;
using TestTaskCrossager.Helpers;

namespace TestTaskCrossager.Errors
{
    public static class ErrorExtensions
    {
        public static ActionResult ToActionResult(this ControllerBase controller,
            Result result)
        {
            if (!result.IsSuccess)
            {
                return controller.CreateErrorResult(result.Error);
            }

            return controller.Ok();
        }

        public static ActionResult ToActionResult<T>(this ControllerBase controller,
            Result<T> result, SuccessStatus successStatus)
        {
            if (!result.IsSuccess)
            {
                return controller.CreateErrorResult(result.Error);
            }

            return successStatus switch
            {
                SuccessStatus.Created =>  controller.StatusCode(
                                                    StatusCodes.Status201Created,
                                                    result.Value),

                SuccessStatus.Ok => controller.Ok(result.Value),

                _ => throw new ArgumentOutOfRangeException(nameof(successStatus), successStatus, "Unsupported success status.")
            };
        }

        private static ActionResult CreateErrorResult(this ControllerBase controller, Error error)
        {
            return error.Code switch
            {
                ErrorCode.ServerError => controller.CreateServerError(),

                ErrorCode.GroupNotFound => controller.CreateProblemDetails(StatusCodes.Status404NotFound, error),
                
                ErrorCode.GroupInvalidStatus => controller.CreateProblemDetails(StatusCodes.Status409Conflict, error),

                _ => controller.CreateProblemDetails(StatusCodes.Status400BadRequest, error)
            };
        }

        private static ObjectResult CreateProblemDetails(this ControllerBase controller, int statusCode, Error error)
        {
            var problem = new ProblemDetails
            {
                Title = error.Code.GetDescription(),
                Detail = error.Message,
                Status = statusCode,
                Type = $"https://httpstatuses.com/{statusCode}",
                Instance = controller.HttpContext.Request.Path
            };

            return new ObjectResult(problem)
            {
                StatusCode = statusCode
            };
        }

        private static ObjectResult CreateServerError(this ControllerBase controller)
        {
            var problem = new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Type = "https://httpstatuses.com/500",
                Instance = controller.HttpContext.Request.Path
            };

            problem.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;

            return new ObjectResult(problem)
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }
}
