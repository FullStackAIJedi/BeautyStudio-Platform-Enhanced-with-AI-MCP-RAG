namespace Salon.Application.Employees.Commands.UpdateCertifications
{
    public class UpdateCertificationInputModel
    {
        public string? Title { get; set; }
        public string? Issuer { get; set; }
        public string? CertificateNumber { get; set; }
        public DateTime? IssuedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? DocumentUrl { get; set; }
        public bool? IsVerified { get; set; }
    }
}
