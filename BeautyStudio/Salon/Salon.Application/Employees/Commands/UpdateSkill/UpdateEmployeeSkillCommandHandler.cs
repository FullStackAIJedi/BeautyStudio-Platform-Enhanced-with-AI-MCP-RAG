namespace Salon.Application.Employees.Commands.UpdateSkill
{
    using Microsoft.Extensions.Logging;
    using MediatR;
 
    using SharedKernel.Exceptions;
    using SharedKernel.Results;

    public class UpdateEmployeeSkillCommandHandler
        : IRequestHandler<UpdateEmployeeSkillCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ILogger<UpdateEmployeeSkillCommandHandler> logger;

        public UpdateEmployeeSkillCommandHandler(
            IEmployeeRepository employeeRepository,
            ILogger<UpdateEmployeeSkillCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            UpdateEmployeeSkillCommand request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Updating skill {SkillId} for employee {EmployeeId}.",
                request.SkillId,
                request.EmployeeId);

            if (string.IsNullOrWhiteSpace(request.SkillName))
            {
                return Result.Failure(
                    Error.Validation(
                        "Skill.NameRequired",
                        "Skill name is required."));
            }

            var success = await employeeRepository.UpdateSkillAsync(
                request.EmployeeId,
                request.SkillId,
                request.SkillName.Trim(),
                request.SkillLevel,
                cancellationToken);

            if (!success)
            {
                logger.LogWarning(
                    "Skill {SkillId} was not found for employee {EmployeeId}.",
                    request.SkillId,
                    request.EmployeeId);

                throw new NotFoundException(
                    $"Skill with ID {request.SkillId} was not found for employee {request.EmployeeId}.");
            }

            logger.LogInformation(
                "Successfully updated skill {SkillId} for employee {EmployeeId}.",
                request.SkillId,
                request.EmployeeId);

            return Result.Success();
        }
    }
   
}
