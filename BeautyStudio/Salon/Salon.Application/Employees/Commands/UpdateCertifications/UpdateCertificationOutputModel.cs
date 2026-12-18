namespace Salon.Application.Employees.Commands.UpdateCertifications
{
    public class UpdateCertificationOutputModel
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string Title { get; set; } = default!;
        public string? Issuer { get; set; }
        public string? CertificateNumber { get; set; }
        public DateTime? IssuedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? DocumentUrl { get; set; }
        public bool? IsVerified { get; set; }

    }
}
