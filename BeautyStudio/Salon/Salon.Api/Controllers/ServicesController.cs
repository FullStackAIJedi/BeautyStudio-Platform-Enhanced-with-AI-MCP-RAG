namespace Salon.Api.Controllers
{  
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using MediatR;

    using Salon.Application.Services.Commands.Activate;
    using Salon.Application.Services.Commands.Create;
    using Salon.Application.Services.Commands.Deactivate;
    using Salon.Application.Services.Commands.Delete;
    using Salon.Application.Services.Commands.Edit;

    using Salon.Application.Services.Queries.Details;
    using Salon.Application.Services.Queries.GetServices;
    using Salon.Application.Services.Queries.Search;
     
    [Route("api/salon/services")]
    public class ServicesController : BaseApiController
    {
        private readonly IMediator mediator;
        public ServicesController(IMediator mediator) 
            => this.mediator = mediator;

        /// <summary>
        /// Retrieves a paginated list of services.
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> GetServices(
            [FromQuery] int page = 1,
            [FromQuery] string? search = null)
        {
            return HandleResult(await mediator.Send(
                new GetServicesQuery(
                    page,
                    search)));
        }

        /// <summary>
        /// Creates a new service. Management authorization is required (Level 8+).
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Create(
            [FromBody] CreateServiceCommand command)
            => HandleResult(await mediator.Send(command));

        /// <summary>
        /// Updates an existing service. Management authorization is required.
        /// </summary>
        [HttpPut("{id:int}")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] EditServiceCommand command)
        {
            command.Id = id;
            return HandleResult(await mediator.Send(command));
        }

        /// <summary>
        /// Deletes a service. Management authorization is required.
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Delete(int id)
            => HandleResult(await mediator.Send(
                new DeleteServiceCommand { Id = id }));

        /// <summary> 
        /// Retrieves the public list of services without authentication.
        /// Intended for display on the homepage.
        /// </summary>
        [HttpGet("public")]
        [AllowAnonymous]
        public async Task<IActionResult> PublicSearch(
            [FromQuery] SearchServicesQuery query)
                => HandleResult(await mediator.Send(query));

        /// <summary>
        /// Retrieves the complete list of services.
        /// Authentication is required.
        /// </summary>
        [HttpGet("search")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> Search(
            [FromQuery] SearchServicesQuery query)
                => HandleResult(await mediator.Send(query));
         
        /// <summary>
        /// Retrieves the details of a specific service.
        /// </summary>
        [HttpGet("{id:int}")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> Details(int id)
            => HandleResult(await mediator.Send(
                new ServiceDetailsQuery { Id = id }));
          
        /// <summary>
        /// Deactivates a service using Service.Deactivate() without deleting it from the database.
        /// </summary>
        [HttpPost("{id:int}/deactivate")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Deactivate(int id)
            => HandleResult(await mediator.Send(
                new DeactivateServiceCommand { Id = id }));

        /// <summary>
        /// Reactivates a previously deactivated service.
        /// </summary>
        [HttpPost("{id:int}/activate")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Activate(int id)
            => HandleResult(await mediator.Send(
                new ActivateServiceCommand { Id = id })); 
    }
}
