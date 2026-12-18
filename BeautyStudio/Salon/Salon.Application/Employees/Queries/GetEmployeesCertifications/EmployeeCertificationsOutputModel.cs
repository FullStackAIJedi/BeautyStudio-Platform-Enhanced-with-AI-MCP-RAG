namespace Salon.Application.Employees.Queries.GetEmployeesCertifications
{
    using System;
    using System.Collections.Generic;

    public class EmployeeCertificationsOutputModel
    {
        public EmployeeCertificationsOutputModel(
            IEnumerable<EmployeeCertificationOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<EmployeeCertificationOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }

    public class EmployeeCertificationOutputModel
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; } 
        public string Title { get; set; } = default!;
        public string? Issuer { get; set; }
        public string? CertificateNumber { get; set; }
        public DateTime? IssuedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? DocumentUrl { get; set; }
        public bool IsVerified { get; set; }
    }
}
