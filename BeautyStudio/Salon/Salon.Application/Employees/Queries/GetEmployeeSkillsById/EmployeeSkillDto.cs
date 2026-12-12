namespace Salon.Application.Employees.Queries.GetEmployeeSkillsById
{
    public class EmployeeSkillDto
    {
        public int Id { get; set; } 
        public int EmployeeId { get; set; } 
        public string SkillName { get; set; } = string.Empty; 
        public int SkillLevel { get; set; } 
        public int? VerifiedByEmployeeId { get; set; } 
        public DateTime? VerifiedAt { get; set; }
    }
}
