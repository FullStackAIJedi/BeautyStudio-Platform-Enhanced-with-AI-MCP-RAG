namespace Shop.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using SharedKernel.Results;
    using Shop.Api.Extensions;

    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        => this.ToActionResult(result);

        protected IActionResult HandleResult(Result result)
            => this.ToActionResult(result);
    }
}
