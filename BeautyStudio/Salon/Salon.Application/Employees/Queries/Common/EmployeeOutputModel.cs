namespace Salon.Application.Employees.Queries.Common
{
    using AutoMapper;

    using Salon.Application.Common.Mapping;
    using Salon.Domain.Models.Employees;

    public class EmployeeOutputModel : IMapFrom<Employee>
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public int RoleId { get; set; }
        public int? LocationId { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePhotoUrl { get; set; }
        public int ExperienceYears { get; set; }
        public int EmploymentStatus { get; set; }
        public bool CanReceiveAppointments { get; set; }
        public bool IsVisibleInBooking { get; set; }
        public int Points { get; set; }

        public virtual void Mapping(Profile mapper)
            => mapper.CreateMap<Employee, EmployeeOutputModel>();
    }
}