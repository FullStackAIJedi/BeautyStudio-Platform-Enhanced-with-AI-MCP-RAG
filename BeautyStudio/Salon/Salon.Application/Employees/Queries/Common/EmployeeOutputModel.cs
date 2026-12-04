namespace Salon.Application.Employees.Queries.Common
{
    using AutoMapper;

    using Salon.Application.Common.Mapping;
    using Salon.Domain.Models.Employees;

    public class EmployeeOutputModel : IMapFrom<Employee>
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public string FirstName { get; private set; } = default!;
        public string LastName { get; private set; } = default!;
        public int RoleId { get; private set; }
        public int? LocationId { get; private set; }
        public string? Bio { get; private set; }
        public string? ProfilePhotoUrl { get; private set; }
        public int ExperienceYears { get; private set; }
        public int EmploymentStatus { get; private set; }
        public bool CanReceiveAppointments { get; private set; }
        public bool IsVisibleInBooking { get; private set; }
        public int Points { get; private set; }

        public virtual void Mapping(Profile mapper)
            => mapper.CreateMap<Employee, EmployeeOutputModel>();
    }
}