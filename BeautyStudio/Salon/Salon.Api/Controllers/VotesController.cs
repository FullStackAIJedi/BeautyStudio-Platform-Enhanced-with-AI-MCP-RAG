namespace Salon.Api.Controllers;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Salon.Application.Votes.Commands.Create;

using Salon.Application.Votes.Queries.GetAllByServiceId;
using Salon.Application.Votes.Queries.GetScoreByServiceForEmployeeId;
using Salon.Application.Votes.Queries.GetAllByEmployeeId;
using Salon.Application.Votes.Queries.GetTopScoreByServices;
using Salon.Application.Votes.Queries.GetTopScoreByEmployees;
 
[Route("api/salon/votes")]
public class VotesController : BaseApiController
{
    private readonly IMediator mediator;
    public VotesController(IMediator mediator) => this.mediator = mediator;

    /// <summary>
    /// Creates a vote (only for clients who have paid for the service).
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Authenticated")]
    public async Task<IActionResult> Create([FromBody] CreateVoteCommand command)
        => HandleResult(await this.mediator.Send(command));

    /// <summary>
    /// Gets the overall rating for a specific service.
    /// </summary>
    [HttpGet("service/{serviceId:int}/total")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTotalByService(int serviceId)
        => HandleResult(await this.mediator.Send(
            new GetAllByServiceIdQuery { ServiceId = serviceId }));

    /// <summary>
    /// Gets the rating of a specific employee for a specific service.
    /// </summary>
    [HttpGet("service/{serviceId:int}/employee/{employeeId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByServiceForEmployee(
        int serviceId, 
        int employeeId)
        => HandleResult(await this.mediator.Send(
            new GetScoreByServiceForEmployeeIdQuery { 
                ServiceId = serviceId, 
                EmployeeId = employeeId }));

    /// <summary>
    /// Gets the overall rating for a specific employee.
    /// </summary>
    [HttpGet("employee/{employeeId:int}/total")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTotalByEmployee(int employeeId)
        => HandleResult(await this.mediator.Send(
            new GetAllByEmployeeIdQuery { EmployeeId = employeeId }));

    /// <summary>
    /// Gets the top 10 services by rating.
    /// </summary>
    [HttpGet("top/services")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTopServices([FromQuery] int take = 10)
        => HandleResult(await this.mediator.Send(
            new GetTopScoreByServicesQuery { Take = take }));

    /// <summary>
    /// Gets the top 10 employees by rating.
    /// </summary>
    [HttpGet("top/employees")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTopEmployees([FromQuery] int take = 10)
        => HandleResult(await this.mediator.Send(
            new GetTopScoreByEmployeesQuery { Take = take }));
}
