namespace Salon.Api.Extensions
{ 
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    using Salon.Api.Contracts;
    using SharedKernel.Results;

    public static class ResultHttpMapper
    {
        public static IActionResult ToActionResult<T>(
            this ControllerBase controller,
            Result<T> result)
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(result);

            if (result.IsSuccess)
            {
                return controller.Ok(new ApiResponse<T>(
                    Succeeded: true,
                    Errors: Array.Empty<string>(),
                    Data: result.Value));
            }

            return CreateFailure(controller, result.Errors);
        }

        public static IActionResult ToActionResult(
            this ControllerBase controller,
            Result result)
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(result);

            if (result.IsSuccess)
            {
                return controller.Ok(new ApiResponse(
                    Succeeded: true,
                    Errors: Array.Empty<string>()));
            }

            return CreateFailure(controller, result.Errors);
        }

        private static IActionResult CreateFailure(
            ControllerBase controller,
            IReadOnlyList<Error> errors)
        {
            var statusCode = MapStatusCode(errors[0].Type);
            var isServerError = statusCode >= 500;

            var messages = errors
                .Select(error => isServerError
                    ? "An unexpected error occurred."
                    : error.Message)
                .ToArray();

            return controller.StatusCode(
                statusCode,
                new ApiResponse(
                    Succeeded: false,
                    Errors: messages));
        }

        private static int MapStatusCode(ErrorType type) => type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };
    } 
}
