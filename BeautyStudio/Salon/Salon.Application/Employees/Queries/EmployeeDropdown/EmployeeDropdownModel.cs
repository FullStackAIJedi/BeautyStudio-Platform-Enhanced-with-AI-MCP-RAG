namespace Salon.Application.Employees.Queries.EmployeeDropdown
{
    using AutoMapper; 

    using Salon.Application.Common.Mapping;
    using Salon.Domain.Models.Employees;

    public class EmployeeDropdownModel : IMapFrom<Employee>
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }

        public virtual void Mapping(Profile mapper)
        {
            mapper.CreateMap<Employee, EmployeeDropdownModel>()
                .ForMember(
                    dest => dest.EmployeeId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.AvatarUrl,
                    opt => opt.MapFrom(src => src.ProfilePhotoUrl));
        }
    }
}
