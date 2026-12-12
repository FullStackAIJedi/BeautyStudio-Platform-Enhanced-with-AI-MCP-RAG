namespace Salon.Application.Employees.Services
{
    using System.Threading;
    using System.Threading.Tasks;

    using Salon.Application.Employees.Commands.AddCertifications;
  
    using SharedKernel.Results; 
 
    public interface IEmployeeService
    { 
        Task<Result> AddCertification(
            AddEmployeeCertificationInputModel certification,
            CancellationToken cancellationToken);
    } 
}
