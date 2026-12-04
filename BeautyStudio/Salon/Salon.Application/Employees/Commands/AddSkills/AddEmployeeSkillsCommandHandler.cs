namespace Salon.Application.Employees.Commands.AddSkills
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AddEmployeeSkillsCommandHandler : IRequestHandler<AddEmployeeSkillsCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AddEmployeeSkillsCommandHandler> logger;

        public AddEmployeeSkillsCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<AddEmployeeSkillsCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            AddEmployeeSkillsCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.employeeRepository.AddSkills(
                request.EmployeeId,
                request.Skills,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Employee skills added. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, SkillCount: {SkillCount}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.Skills.Count);

            return Result.Success();
        }
    }
}
