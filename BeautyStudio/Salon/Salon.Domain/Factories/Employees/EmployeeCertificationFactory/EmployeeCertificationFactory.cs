namespace Salon.Domain.Factories.Employees.EmployeeCertificationFactory
{ 
    using Salon.Domain.Models.Employees;

    public class EmployeeCertificationFactory : IEmployeeCertificationFactory
    {
        private int employeeId;
        private string title = default!;
        private string? issuer;
        private string? certificateNumber;
        private DateTime? issuedAt;
        private DateTime? expiresAt;
        private string? documentUrl;
        private bool isVerified;

        public IEmployeeCertificationFactory WithEmployeeId(int employeeId)
        {
            this.employeeId = employeeId;
            return this;
        }

        public IEmployeeCertificationFactory WithTitle(string title)
        {
            this.title = title;
            return this;
        }

        public IEmployeeCertificationFactory WithIssuer(string? issuer)
        {
            this.issuer = issuer;
            return this;
        }

        public IEmployeeCertificationFactory WithCertificateNumber(string? certificateNumber)
        {
            this.certificateNumber = certificateNumber;
            return this;
        }

        public IEmployeeCertificationFactory WithIssuedAt(DateTime? issuedAt)
        {
            this.issuedAt = issuedAt;
            return this;
        }

        public IEmployeeCertificationFactory WithExpiresAt(DateTime? expiresAt)
        {
            this.expiresAt = expiresAt;
            return this;
        }

        public IEmployeeCertificationFactory WithDocumentUrl(string? documentUrl)
        {
            this.documentUrl = documentUrl;
            return this;
        }

        public IEmployeeCertificationFactory WithIsVerified(bool isVerified)
        {
            this.isVerified = isVerified;
            return this;
        }

        public EmployeeCertification Build()
            => new EmployeeCertification(
                this.employeeId,
                this.title,
                this.issuer,
                this.certificateNumber,
                this.issuedAt,
                this.expiresAt,
                this.documentUrl,
                this.isVerified);
    } 
}
