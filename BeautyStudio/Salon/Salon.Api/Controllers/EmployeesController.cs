namespace Salon.Api.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using MediatR;

    using Salon.Application.Employees.Commands.AddCertifications;
    using Salon.Application.Employees.Commands.AddSkills;
    using Salon.Application.Employees.Commands.AssignEmployeesToService;
    using Salon.Application.Employees.Commands.AssignEmployeeToService;
    using Salon.Application.Employees.Commands.CreatePortfolioItem;
    using Salon.Application.Employees.Commands.DeleteCertifications;
    using Salon.Application.Employees.Commands.DeletePortfolioItem;
    using Salon.Application.Employees.Commands.DeleteSkills;
    using Salon.Application.Employees.Commands.RemoveEmployeeFromService;
    using Salon.Application.Employees.Commands.UpdatePortfolioItem;
    using Salon.Application.Employees.Commands.UpdateProfile;
    using Salon.Application.Employees.Commands.UpdateCertifications;
    using Salon.Application.Employees.Commands.UpdateSkill;

    using Salon.Application.Employees.Queries.Details;
    using Salon.Application.Employees.Queries.EmployeeDropdown;
    using Salon.Application.Employees.Queries.GetEmployeeCertificationsById;
    using Salon.Application.Employees.Queries.GetEmployeePortfolio;
    using Salon.Application.Employees.Queries.GetEmployeesCertifications;
    using Salon.Application.Employees.Queries.GetEmployeeServices;
    using Salon.Application.Employees.Queries.GetEmployeeSkills;
    using Salon.Application.Employees.Queries.GetEmployeeSkillsById;
    using Salon.Application.Employees.Queries.GetServiceEmployees;
    using Salon.Application.Employees.Queries.Search;
 
    [Route("api/salon/employees")]
    public class EmployeesController : BaseApiController
    {
        private readonly IMediator mediator;
        public EmployeesController(IMediator mediator) 
            => this.mediator = mediator;

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetEmployeesForDropdown(
            [FromQuery] EmployeeDropdownQuery query,
            CancellationToken cancellationToken)
                => HandleResult(await mediator.Send(query));

        /// <summary>
        /// Retrieves the public list of employees (for the booking page).
        /// </summary>
        [HttpGet("public")]
        [AllowAnonymous]
        public async Task<IActionResult> PublicSearch(
            [FromQuery] SearchEmployeesQuery query)
                => HandleResult(await mediator.Send(query));

        /// <summary>
        /// Retrieves the complete list of employees. Employee authorization is required (Level 1+).
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> Search(
            [FromQuery] SearchEmployeesQuery query)
                => HandleResult(await this.mediator.Send(query));

        /// <summary>
        /// Retrieves the details of an employee.
        /// </summary>
        [HttpGet("{id:int}")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> Details(int id)
            => HandleResult(await mediator.Send(
                new EmployeeDetailsQuery { Id = id }));

        /// <summary>
        /// Updates the current employee's own profile.
        /// </summary>
        [HttpPut("me")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> Update(
            [FromBody] UpdateEmployeeProfileCommand command)
                => HandleResult(await mediator.Send(command));
         
        /// <summary>
        /// Retrieves the services assigned to a specific employee.
        /// Employee authorization is required.
        /// </summary>
        [HttpGet("{id:int}/services")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> GetEmployeeServices(int id)
            => HandleResult(await mediator.Send(
                new GetEmployeeServicesQuery { EmployeeId = id }));

        /// <summary>
        /// Retrieves the employees assigned to a specific service.
        /// Authentication is not required.
        /// </summary> 
        [HttpGet("{id:int}/employees")]  //GET /api/services/2/employees
        [AllowAnonymous]
        public async Task<IActionResult> GetServiceEmployees(int id)
            => HandleResult(await mediator.Send(
                new GetServiceEmployeesQuery { ServiceId = id }));

        /// <summary>
        /// Assigns multiple employees to a specific service.
        /// Management authorization is required.
        /// </summary>
        [HttpPut("{id:int}/employees")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> AssignEmployeesToService(
            int id, 
            [FromBody] AssignServiceEmployeesCommand command)
        {
            if (id != command.ServiceId) return BadRequest();
            return HandleResult(await mediator.Send(command));
        }

        /// <summary>
        /// Assigns a specific employee to a service.
        /// Management authorization is required.
        /// </summary>
        [HttpPost("{id:int}/employees/{employeeId:int}")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> AssignEmployeeToService(
            int id, 
            int employeeId, 
            [FromBody] AssignEmployeeToServiceCommand command)
        {
            if (id != command.ServiceId || employeeId != command.EmployeeId) 
                return BadRequest();

            return HandleResult(await mediator.Send(command));
        }

        /// <summary>
        /// Removes an employee from a specific service.
        /// Management authorization is required.
        /// </summary>
        [HttpDelete("{id:int}/employees/{employeeId:int}")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> RemoveEmployeeFromService(
            int id, 
            int employeeId)
            => HandleResult(await this.mediator.Send(
                new RemoveEmployeeFromServiceCommand { 
                    ServiceId = id, EmployeeId = employeeId 
                }));

        // Skills

        /// <summary>
        /// Adds one or more skills (SkillName, SkillLevel) to an employee using Employee.AddSkill.
        /// Management authorization is required.
        /// </summary>
        [HttpPost("{id:int}/skills")]
        //[Authorize(Policy = "Management")]
        public async Task<IActionResult> AddSkills(
            int id, 
            [FromBody] AddEmployeeSkillsCommand command)
        {
            command.EmployeeId = id;
            return HandleResult(await mediator.Send(command));
        }

        /// <summary>
        /// Retrieves a paginated list of employee skills.
        /// </summary>
        [HttpGet("skills")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> GetSkills(
            [FromQuery] int page = 1,
            [FromQuery] string? search = null)
                => HandleResult(await this.mediator.Send(
                    new GetEmployeeSkillsQuery(page, search)));

        /// <summary>
        /// Retrieves all skills assigned to a specific employee.
        /// </summary>
        [HttpGet("{id:int}/skills")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> GetEmployeeSkills(
            int id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            return HandleResult(await mediator.Send(
                new GetEmployeeSkillsByIdQuery
                {
                    EmployeeId = id,
                    Page = page,
                    PageSize = pageSize,
                    Search = search
                },
                cancellationToken));
        }

        /// <summary>
        /// Deletes one or more skills from an employee by their IDs.
        /// Management authorization is required.
        /// </summary>
        [HttpDelete("{id:int}/skills")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> DeleteSkills(
            int id, 
            [FromBody] DeleteEmployeeSkillsCommand command)
        {
            command.EmployeeId = id;
            return HandleResult(await mediator.Send(command));
        }

        /// <summary>
        /// Retrieves a paginated list of employee certifications.
        /// </summary>
        [HttpGet("certifications")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> GetCertificates( 
            [FromQuery] int page = 1,
            [FromQuery] string? search = null)
        {
            return HandleResult(await mediator.Send(
                new GetEmployeeCertificationsQuery(
                    page, 
                    search)));
        } 
         
        /// <summary>
        /// Updates an existing skill of an employee.
        /// Management authorization is required.
        /// </summary>
        [HttpPut("{id:int}/skills/{skillId:int}")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> UpdateSkill(
            int id,
            int skillId,
            [FromBody] UpdateEmployeeSkillCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = id;
            command.SkillId = skillId;

            return HandleResult(
                await mediator.Send(
                    command, cancellationToken));
        }

        // Certifications

        /// <summary>
        /// Retrieves a paginated list of certifications for an employee.
        /// </summary>
        [HttpGet("my-certifications/{employeeId}")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> GetMyCertifications(
            [FromRoute] int employeeId,
            [FromQuery] int page = 1,
            [FromQuery] string? search = null)
                => HandleResult(await mediator.Send(
                    new GetEmployeeCertificationsByIdQuery(
                        employeeId, 
                        page, 
                        search)));

        /// <summary>
        /// Adds a certification to an employee.
        /// </summary>
        /// <remarks>
        /// The certification includes Title, Issuer, CertificateNumber,
        /// IssuedAt, ExpiresAt and DocumentUrl.
        /// Employee authorization is required.
        /// </remarks>
        [HttpPost("{id:int}/certifications")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> AddCertifications(
            int id, 
            [FromBody] AddEmployeeCertificationsCommand command)
        {
            command.EmployeeId = id;
            return HandleResult(await this.mediator.Send(command));
        }

        [HttpPut("{employeeId:int}/certifications/{certificationId:int}")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> UpdateCertification(
            int employeeId,
            int certificationId,
            [FromBody] UpdateCertificationInputModel input,
            CancellationToken cancellationToken)
        {
            var command = new UpdateEmployeeCertificationCommand
            {
                EmployeeId = employeeId,
                CertificationId = certificationId,
                Input = input
            };

            return HandleResult(
                await mediator.Send(
                    command, 
                    cancellationToken));
        }

        /// <summary>
        /// Deletes one or more certifications from an employee by their IDs.
        /// </summary>
        /// <remarks>
        /// Employee authorization is required.
        /// </remarks>
        [HttpDelete("{id:int}/certifications")]
        [Authorize(Policy = "Employee")]
        public async Task<IActionResult> DeleteCertifications(
            int id, 
            [FromBody] DeleteEmployeeCertificationsCommand command)
        {
            command.EmployeeId = id;
            return HandleResult(await this.mediator.Send(command));
        }

        // PortfolioItem

        // GET: api/employees/1/portfolio?page=1&search=hair
        [HttpGet("{employeeId:int}/portfolio")]
        public async Task<IActionResult> GetPortfolioItemByEmployeeId(
            int employeeId,
            [FromQuery] int page = 1,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
               => HandleResult(await mediator.Send(
                    new GetEmployeePortfolioQuery(
                        employeeId,
                        page,
                        10,
                        search),
                    cancellationToken));

        // POST: api/employees/1/portfolio
        [HttpPost("{employeeId:int}/portfolio")]
        public async Task<IActionResult> CreatePortfolioItem(
            int employeeId,
            [FromBody] CreatePortfolioItemCommand command,
            CancellationToken cancellationToken)
                => HandleResult(await mediator.Send(
                    command, 
                    cancellationToken));

        // PUT: api/employees/1/portfolio/10
        [HttpPut("{employeeId:int}/portfolio/{id:int}")]
        public async Task<IActionResult> UpdatePortfolioItem(
            int employeeId,
            int id,
            [FromBody] UpdatePortfolioItemCommand command,
            CancellationToken cancellationToken)
                => HandleResult(await mediator.Send(
                    command, 
                    cancellationToken));

        // DELETE: api/employees/1/portfolio/10
        [HttpDelete("{employeeId:int}/portfolio/{id:int}")]
        public async Task<IActionResult> DeletePortfolioItem(
            int employeeId,
            int id,
            CancellationToken cancellationToken)
        { 
            return HandleResult(await this.mediator.Send(
                new DeletePortfolioItemCommand(employeeId, id), 
                cancellationToken));
        }
    }
}
