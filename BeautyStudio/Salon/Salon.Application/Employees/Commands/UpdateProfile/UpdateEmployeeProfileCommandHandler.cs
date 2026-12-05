namespace Salon.Application.Employees.Commands.UpdateProfile
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using SharedKernel.Results;
    using SharedKernel.Security;

    public class UpdateEmployeeProfileCommandHandler : 
        IRequestHandler<UpdateEmployeeProfileCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser; 
        private readonly ILogger<UpdateEmployeeProfileCommandHandler> logger;

        public UpdateEmployeeProfileCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<UpdateEmployeeProfileCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            UpdateEmployeeProfileCommand request, 
            CancellationToken cancellationToken)
        {
            var findResult = await employeeRepository
                .FindByUserId(this.currentUser.UserId, cancellationToken);

            if (findResult.IsFailure) 
                return findResult; 

            var employee = findResult.Value;

            employee.UpdateProfile(
                request.FirstName,
                request.LastName,
                request.Bio,
                request.Email,
                request.UserName,
                request.PhoneNumber,
                request.ProfilePhotoUrl,
                request.ExperienceYears,
                request.EmploymentStatus,
                request.CanReceiveAppointments,
                request.IsVisibleInBooking);

            await employeeRepository.Save(employee, cancellationToken);

            logger.LogInformation(
                "Employee profile updated. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}",
                currentUser.UserId,
                employee.Id);

            return Result.Success();
        }
    }
}
