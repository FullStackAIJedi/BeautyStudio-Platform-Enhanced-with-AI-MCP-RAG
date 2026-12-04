namespace Salon.Api.Controllers
{ 
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using MediatR;

    using Salon.Application.Categories.Commands.Create;
    using Salon.Application.Categories.Commands.Delete;
    using Salon.Application.Categories.Commands.Edit;

    using Salon.Application.Categories.Queries.Search;

    [ApiController]
    [Route("api/salon/categories")]
    public class CategoriesController : BaseApiController
    {
        private readonly IMediator mediator;
        public CategoriesController(IMediator mediator) => this.mediator = mediator;

        /// <summary>
        /// Retrieves all categories.
        /// This endpoint is publicly accessible and does not require authentication.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] SearchCategoriesQuery query)
            => HandleResult(await this.mediator.Send(query));

        /// <summary>
        /// Creates a new category.
        /// Only users with the Boss role are authorized.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "BossOnly")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
            => HandleResult(await this.mediator.Send(command));

        /// <summary>
        /// Updates an existing category.
        /// Only users with the Boss role are authorized.
        /// </summary>
        [HttpPut("{id:int}")]
        [Authorize(Policy = "BossOnly")]
        public async Task<IActionResult> Edit(int id, [FromBody] EditCategoryCommand command)
        {
            command.Id = id;
            return HandleResult(await this.mediator.Send(command));
        }

        /// <summary>
        /// Deletes an existing category.
        /// Only users with the Boss role are authorized.
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "BossOnly")]
        public async Task<IActionResult> Delete(int id)
            => HandleResult(await this.mediator.Send(new DeleteCategoryCommand { Id = id }));
    }
}
