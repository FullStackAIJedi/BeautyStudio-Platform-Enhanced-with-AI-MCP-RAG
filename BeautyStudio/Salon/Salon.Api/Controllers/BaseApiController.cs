namespace Salon.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    using Salon.Api.Extensions;
    using SharedKernel.Results;

    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        => this.ToActionResult(result);

        protected IActionResult HandleResult(Result result)
            => this.ToActionResult(result);
    }
}
