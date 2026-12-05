namespace Salon.Application.Employees.Queries.Details
{
    using AutoMapper;

    using Salon.Application.Employees.Queries.Common; 
    using Salon.Domain.Models.Employees;
    using Salon.Domain.Models.Locations;

    public class EmployeeDetailsOutputModel : EmployeeOutputModel
    { 
        public int TotalPortfolioItems { get; private set; }

        public LocationOutputModel? Location { get; set; }
        public List<EmployeeSkillOutputModel> Skills { get; set; } = new();
        public List<EmployeeCertificationOutputModel> Certifications { get; set; } = new();  
         
        public override void Mapping(Profile mapper)
        {
            mapper.CreateMap<Employee, EmployeeDetailsOutputModel>()
                .IncludeBase<Employee, EmployeeOutputModel>() 
                .ForMember(d => d.Skills, opt => opt.MapFrom(s => s.Skills)) 
                .ForMember(d => d.Certifications, opt => opt.MapFrom(s => s.Certifications));
             
            mapper.CreateMap<EmployeeSkill, EmployeeSkillOutputModel>();
            mapper.CreateMap<EmployeeCertification, EmployeeCertificationOutputModel>(); 
            mapper.CreateMap<Location, LocationOutputModel>();
        } 
    }
}
