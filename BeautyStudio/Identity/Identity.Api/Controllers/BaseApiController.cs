namespace Identity.Api.Controllers
{
    using Identity.Api.Extensions;
    using Microsoft.AspNetCore.Mvc;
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
