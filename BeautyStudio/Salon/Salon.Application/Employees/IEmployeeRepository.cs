namespace Salon.Application.Employees
{ 
    using Salon.Application.Employees.Commands.AddCertifications;
    using Salon.Application.Employees.Commands.AddSkills;
    using Salon.Application.Employees.Queries.Common;
    using Salon.Application.Employees.Queries.Details;
    using Salon.Application.Services.Queries.Common;

    using Salon.Domain.Models.Employees;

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

        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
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

        Task<Result> AddSkills(
            int employeeId, 
            List<SkillDto> skills, 
            CancellationToken cancellationToken);

        Task<Result> DeleteSkills(
            int employeeId, 
            List<int> skillIds, 
            CancellationToken cancellationToken);

        Task<Result> AddCertifications(
            int employeeId, 
            List<CertDto> certs, 
            CancellationToken cancellationToken);

        Task<Result> DeleteCertifications(
            int employeeId, 
            List<int> certIds, 
            CancellationToken cancellationToken);

        Task<Result<IEnumerable<EmployeeOutputModel>>> GetServiceEmployees(
            int serviceId,
            CancellationToken cancellationToken);
    }
}
