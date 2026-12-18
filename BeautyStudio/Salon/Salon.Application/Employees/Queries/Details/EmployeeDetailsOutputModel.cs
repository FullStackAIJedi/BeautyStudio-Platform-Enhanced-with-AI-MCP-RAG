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
          
    }
}
