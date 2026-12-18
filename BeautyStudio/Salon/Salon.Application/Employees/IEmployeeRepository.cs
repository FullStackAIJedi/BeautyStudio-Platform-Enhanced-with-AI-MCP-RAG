namespace Salon.Application.Employees
{
    using Salon.Application.Employees.Commands.UpdateCertifications;

    using Salon.Application.Employees.Queries.Common;
    using Salon.Application.Employees.Queries.Details;
    using Salon.Application.Employees.Queries.EmployeeDropdown;
    using Salon.Application.Employees.Queries.GetEmployeesCertifications;
    using Salon.Application.Employees.Queries.GetEmployeeSkills;
    using Salon.Application.Employees.Queries.GetEmployeeSkillsById;
    using Salon.Application.Services.Queries.Common;

    using Salon.Domain.Models.Employees;
    using Salon.Domain.Models.Portfolio;

    using SharedKernel.Models;
    using SharedKernel.Results;

    public interface IEmployeeRepository
    {
        Task<Result<Employee>> Find(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<Employee>> FindByUserId(
            int userId, 
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<TOutputModel>>> 
            GetListings<TOutputModel>(
            Specification<Employee> specification, 
            int skip = 0, 
            int take = int.MaxValue, 
            CancellationToken cancellationToken = default);

        Task<Result<EmployeeDetailsOutputModel>> GetDetails(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<int>> Total(
            Specification<Employee> specification, 
            CancellationToken cancellationToken = default);

        Task Save(
            Employee employee, 
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<ServiceOutputModel>>> GetEmployeeServices(
            int employeeId, 
            CancellationToken cancellationToken);

        Task<Result> AssignEmployeeToService(
            int employeeId, 
            int serviceId, 
            CancellationToken cancellationToken);

        Task<Result> RemoveEmployeeFromService(
            int employeeId, 
            int serviceId, 
            CancellationToken cancellationToken);
         
        Task<Result> DeleteSkills(
            int employeeId, 
            List<int> skillIds, 
            CancellationToken cancellationToken);

        Task<bool> AddSkillAsync(
            int employeeId,
            string skillName,
            int skillLevel,
            CancellationToken cancellationToken);

        Task<EmployeeSkillsByIdOutputModel> GetEmployeeSkillsById(
            int employeeId,
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<bool> UpdateSkillAsync(
            int employeeId,
            int skillId,
            string skillName,
            int skillLevel,
            CancellationToken cancellationToken);

        Task<EmployeeCertificationsOutputModel> GetEmployeeCertifications(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<EmployeeCertificationsOutputModel> GetEmployeeCertificationsById(
            int employeeId,
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<EmployeeSkillsOutputModel> GetEmployeeSkills(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<Result> AddCertification( 
            EmployeeCertification certification,
            CancellationToken cancellationToken);

        Task<Result<EmployeeCertification>> UpdateEmployeeCertification(
            int employeeId,
            int certificationId,
            UpdateCertificationInputModel input,
            CancellationToken cancellationToken);

        Task<Result> DeleteCertifications(
            int employeeId, 
            List<int> certIds, 
            CancellationToken cancellationToken);

        Task<Result<IEnumerable<EmployeeOutputModel>>> GetServiceEmployees(
            int serviceId,
            CancellationToken cancellationToken);

        Task<Result<IEnumerable<EmployeeDropdownModel>>> GetDropdownListings(
            string? firstName,
            string? lastName,
            int skip = 0,
            int take = int.MaxValue,
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<PortfolioItem>>> GetByEmployeeIdAsync(
            int employeeId,
            string? search,
            int skip,
            int take,
            CancellationToken cancellationToken);

        Task<Result<PortfolioItem>> GetByIdAndEmployeeIdAsync(
            int id,
            int employeeId,
            CancellationToken cancellationToken);

        Task<Result> AddAsync(
            PortfolioItem item,
            CancellationToken cancellationToken);

        Task<Result> Delete(
            PortfolioItem item,
            CancellationToken cancellationToken);

        Task<Result> UpdateAsync(
            PortfolioItem item,
            CancellationToken cancellationToken);
    }
}
