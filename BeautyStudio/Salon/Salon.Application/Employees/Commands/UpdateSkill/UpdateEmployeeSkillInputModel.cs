namespace Salon.Application.Employees.Commands.UpdateSkill
{
    public class UpdateEmployeeSkillInputModel
    {
        public string SkillName { get; set; } = default!;

        public int SkillLevel { get; set; } = 1;
    }
}
