namespace Salon.Api.Controllers
{ 
    using MediatR;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using Salon.Application.Clients.Commands.Create;
    using Salon.Application.Clients.Commands.Delete;
    using Salon.Application.Clients.Commands.UpdateMyProfile;
    using Salon.Application.Clients.Commands.UpdateNotes;

    using Salon.Application.Clients.Queries.Details;
    using Salon.Application.Clients.Queries.MyClientProfile;
    using Salon.Application.Clients.Queries.Search;

    [ApiController]
    [Route("api/salon/clients")]
    public class ClientsController : BaseApiController
    {
        private readonly IMediator mediator;
        public ClientsController(IMediator mediator) 
            => this.mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateClientCommand command)
                => HandleResult(await mediator.Send(command));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
            => HandleResult(await mediator.Send(
                new DeleteClientCommand { ClientId = id }));

        /// <summary>
        /// Retrieves the list of clients – employees only (Level 1+).
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> Search(
            [FromQuery] SearchClientsQuery query)
                => HandleResult(await mediator.Send(query));

        /// <summary>
        /// Retrieves the details of a specific client.
        /// </summary>
        [HttpGet("{id:int}")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> Details(int id)
            => HandleResult(await mediator.Send(
                new ClientDetailsQuery { Id = id }));

        /// <summary>
        /// Creates, updates, or clears client notes.
        /// Notes are cleared when null or an empty string is provided.
        /// </summary>
        [HttpPut("{id:int}/notes")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> UpsertNotes(
            int id, 
            [FromBody] UpdateClientNotesCommand command)
        {
            command.ClientId = id;
            return HandleResult(await mediator.Send(command));
        }

        /// <summary>
        /// Retrieves the current client's profile, including loyalty points and membership level.
        /// </summary>
        [HttpGet("me")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> MyProfile()
            => HandleResult(await mediator.Send(
                new MyClientProfileQuery()));

        /// <summary>
        /// Partially updates the current client's profile.
        /// Only the fields provided in the request are updated.
        /// </summary>
        [HttpPatch("me")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] UpdateMyClientProfileCommand command)
                => HandleResult(await mediator.Send(command));
    }
}
