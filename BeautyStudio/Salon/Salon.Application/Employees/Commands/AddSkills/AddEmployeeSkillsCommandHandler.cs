namespace Salon.Application.Employees.Commands.AddSkills
{
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;

    using MediatR;
 
    using SharedKernel.Exceptions;
    using SharedKernel.Results; 

    public class AddEmployeeSkillsCommandHandler
        : IRequestHandler<AddEmployeeSkillsCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository; 
        private readonly ILogger<AddEmployeeSkillsCommandHandler> logger;

        public AddEmployeeSkillsCommandHandler(
            IEmployeeRepository employeeRepository, 
            ILogger<AddEmployeeSkillsCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository; 
            this.logger = logger;
        }

        public async Task<Result> Handle(
            AddEmployeeSkillsCommand request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Adding skill {SkillName} for employee {EmployeeId}.",
                request.SkillName,
                request.EmployeeId);

            var success = await this.employeeRepository.AddSkillAsync(
                request.EmployeeId,
                request.SkillName.Trim(),
                request.SkillLevel,
                cancellationToken);

            if (!success)
            {
                logger.LogWarning(
                    "Employee {EmployeeId} was not found. Skill could not be added.",
                    request.EmployeeId);

                throw new NotFoundException(
                    $"Employee with ID {request.EmployeeId} was not found.");
            }

            logger.LogInformation(
                "Successfully added skill {SkillName} for employee {EmployeeId}.",
                request.SkillName,
                request.EmployeeId);

            return Result.Success();
        }
    }
}