namespace Salon.Application.Employees.Commands.CreateEmployeeFromEvent
{
    using MediatR;
    using SharedKernel.Results;

    public class CreateEmployeeFromEventCommand : IRequest<Result>
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int LocationId { get; set; }
        public string Email { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Avatar { get; set; }
    }
}
