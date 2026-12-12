namespace Salon.Domain.Factories.Employees.EmployeeCertificationFactory
{
    using Salon.Domain.Models.Employees; 

    public interface IEmployeeCertificationFactory
    {
        IEmployeeCertificationFactory WithEmployeeId(int employeeId);

        IEmployeeCertificationFactory WithTitle(string title);

        IEmployeeCertificationFactory WithIssuer(string? issuer);

        IEmployeeCertificationFactory WithCertificateNumber(string? certificateNumber);

        IEmployeeCertificationFactory WithIssuedAt(DateTime? issuedAt);

        IEmployeeCertificationFactory WithExpiresAt(DateTime? expiresAt);

        IEmployeeCertificationFactory WithDocumentUrl(string? documentUrl);

        IEmployeeCertificationFactory WithIsVerified(bool isVerified);

        EmployeeCertification Build();
    } 
}
