namespace Salon.Application.Employees.Queries.Details
{
    public class EmployeeSkillOutputModel
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string SkillName { get; set; } = default!;
        public int SkillLevel { get; set; }
        public int? VerifiedByEmployeeId { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}