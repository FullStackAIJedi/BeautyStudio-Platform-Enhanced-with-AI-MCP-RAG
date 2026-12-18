namespace Salon.Application.Employees.Commands.CreateEmployeeFromEvent
{
    using Microsoft.Extensions.Logging; 
    using MediatR;

    using Salon.Application.Employees; 
    using Salon.Domain.Factories.Employees;

    using SharedKernel.Results;

    public class CreateEmployeeFromEventCommandHandler :
        IRequestHandler<CreateEmployeeFromEventCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ILogger<CreateEmployeeFromEventCommandHandler> _logger;

        public CreateEmployeeFromEventCommandHandler(
            IEmployeeRepository employeeRepository,
            ILogger<CreateEmployeeFromEventCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this._logger = logger;
        }

        public async Task<Result> Handle(
            CreateEmployeeFromEventCommand request,
            CancellationToken cancellationToken)
        {
            Console.WriteLine($"[Handler] START UserId={request.UserId} " +
                $"RoleId={request.RoleId} Email={request.Email} FirstName={request.FirstName}");
            var existingResult =
                await employeeRepository
                .FindByUserId(request.UserId, cancellationToken);

            if (existingResult.IsSuccess)
            {
                _logger.LogInformation(
                    "Employee with UserId {UserId} already exists. " +
                    "Skipping creation.",
                    request.UserId);

                return Result.Success();
            }

            var employee = new EmployeeFactory()
                .WithUserId(request.UserId)
                .WithFirstName(request.FirstName)
                .WithLocationId(request.LocationId)
                .WithLastName(request.LastName)
                .WithRoleId(request.RoleId)
                .WithPhoneNumber(request.PhoneNumber ?? string.Empty)
                .WithEmail(request.Email)
                .WithUserName(request.UserName ?? string.Empty)
                .Build();
             
            await employeeRepository.
                Save(employee, cancellationToken);

            _logger.LogInformation(
                "Client successfully created from event for UserId {UserId}",
                request.UserId);

            return Result.Success();
        }
    }
}
