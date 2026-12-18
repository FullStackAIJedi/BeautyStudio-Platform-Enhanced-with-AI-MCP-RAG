namespace Salon.Domain.Models.Employees
{
    using SharedKernel.Models;

    public class EmployeeCertification : Entity<int>
    {
        internal EmployeeCertification( 
            int employeeId,
            string title,
            string? issuer = null,
            string? certificateNumber = null,
            DateTime? issuedAt = null,
            DateTime? expiresAt = null,
            string? documentUrl = null,
            bool isVerified = false)
        {
            this.EmployeeId = employeeId;
            this.Title = title;
            this.Issuer = issuer;
            this.CertificateNumber = certificateNumber;
            this.IssuedAt = issuedAt;
            this.ExpiresAt = expiresAt;
            this.DocumentUrl = documentUrl;
            this.IsVerified = isVerified;
        }

        private EmployeeCertification() { }

        public int EmployeeId { get; private set; }
        public string Title { get; private set; } = default!;
        public string? Issuer { get; private set; }
        public string? CertificateNumber { get; private set; }
        public DateTime? IssuedAt { get; private set; }
        public DateTime? ExpiresAt { get; private set; }
        public string? DocumentUrl { get; private set; }
        public bool IsVerified { get; private set; }
        public Employee Employee { get; private set; } = default!;

        public void Update(
            string? title,
            string? issuer,
            string? certificateNumber,
            DateTime? issuedAt,
            DateTime? expiresAt,
            string? documentUrl,
            bool? isVerified)
        {
            if (title is not null)
                Title = title;

            if (issuer is not null)
                Issuer = issuer;

            if (certificateNumber is not null)
                CertificateNumber = certificateNumber;

            if (issuedAt.HasValue)
                IssuedAt = issuedAt.Value;

            if (expiresAt.HasValue)
                ExpiresAt = expiresAt.Value;

            if (documentUrl is not null)
                DocumentUrl = documentUrl;

            if (isVerified.HasValue)
                IsVerified = isVerified.Value;
        }
    }
}