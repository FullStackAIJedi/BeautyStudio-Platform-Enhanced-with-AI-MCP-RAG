namespace Salon.Application.Employees.Commands.UpdateProfile
{ 
    using MediatR;
    using SharedKernel.Results;

    public class UpdateEmployeeProfileCommand : IRequest<Result>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Bio { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePhotoUrl { get; set; }

        public int? ExperienceYears { get; set; }
        public int? EmploymentStatus { get; set; }
        public bool? CanReceiveAppointments { get; set; }
        public bool? IsVisibleInBooking { get; set; }
    }
}
