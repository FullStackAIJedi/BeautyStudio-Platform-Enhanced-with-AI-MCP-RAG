namespace Salon.Application.Employees.Commands.DeleteSkills
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeleteEmployeeSkillsCommandHandler : IRequestHandler<DeleteEmployeeSkillsCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeleteEmployeeSkillsCommandHandler> logger;

        public DeleteEmployeeSkillsCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<DeleteEmployeeSkillsCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            DeleteEmployeeSkillsCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.employeeRepository.DeleteSkills(
                request.EmployeeId,
                request.SkillIds,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Employee skills deleted. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, SkillCount: {SkillCount}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.SkillIds.Count);

            return Result.Success();
        }
    }
}
