namespace Salon.Application.Employees.Commands.AddSkills
{
    public class AddEmployeeSkillInputModel
    {
        public int ЕmployeeId { get; set; }  
        public string SkillName { get; set; } = default!;
        public int SkillLevel { get; set; } = 1;
    }
}
