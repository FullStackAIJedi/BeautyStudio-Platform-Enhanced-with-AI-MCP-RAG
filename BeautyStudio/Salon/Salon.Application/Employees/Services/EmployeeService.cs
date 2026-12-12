namespace Salon.Application.Employees.Services
{
    using System.Threading;
    using System.Threading.Tasks;

    using Salon.Application.Employees.Commands.AddCertifications;
    using Salon.Application.Employees.Commands.AddSkills;
    using Salon.Domain.Factories.Employees.EmployeeCertificationFactory;
    using Salon.Domain.Factories.Employees.EmployeeSkillFactory;

    using SharedKernel.Results;
  
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository employeeRepository; 
        public EmployeeService(IEmployeeRepository employeeRepository)
            => this.employeeRepository = employeeRepository;
         
        public async Task<Result> AddCertification(
            AddEmployeeCertificationInputModel certification,
            CancellationToken cancellationToken)
        {
            var entity = new EmployeeCertificationFactory()
                .WithEmployeeId(certification.EmployeeId)
                .WithTitle(certification.Title)
                .WithIssuer(certification.Issuer)
                .WithCertificateNumber(certification.CertificateNumber)
                .WithIssuedAt(certification.IssuedAt)
                .WithExpiresAt(certification.ExpiresAt)
                .WithDocumentUrl(certification.DocumentUrl)
                .Build();

            return await employeeRepository.AddCertification( 
                entity,
                cancellationToken);
        }
    } 
}
