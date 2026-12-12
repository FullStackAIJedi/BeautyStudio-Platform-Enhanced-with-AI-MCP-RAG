namespace Salon.Application.Employees.Commands.UpdateProfile
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using SharedKernel.Results;
    using SharedKernel.Security;
    using SharedKernel.Abstractions.Messaging;

    public class UpdateEmployeeProfileCommandHandler : 
        IRequestHandler<UpdateEmployeeProfileCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly IEventBus _eventBus;
        private readonly ILogger<UpdateEmployeeProfileCommandHandler> logger;

        public UpdateEmployeeProfileCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            IEventBus eventBus,
            ILogger<UpdateEmployeeProfileCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this._eventBus = eventBus;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            UpdateEmployeeProfileCommand request, 
            CancellationToken cancellationToken)
        {
            var findResult = await employeeRepository
                .FindByUserId(currentUser.UserId, cancellationToken);

            if (findResult.IsFailure) 
                return findResult; 

            var employee = findResult.Value;

            //in this case is ok to use domainmethod here!  
            employee.Update(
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

            await _eventBus.PublishAsync(
                new SharedKernel.Messages.EmployeeUpdateUserRegisteredEvent
                {
                    UserId = employee.UserId,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Avatar = employee.ProfilePhotoUrl,
                    PhoneNumber = employee.PhoneNumber,
                    Email = employee.Email,
                    UserName = employee.UserName
                });

            logger.LogInformation(
                "Employee profile updated. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}",
                currentUser.UserId,
                employee.Id);

            return Result.Success();
        }
    }
}
