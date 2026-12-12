namespace Salon.Domain.Factories.Employees.EmployeeSkillFactory
{
    using Salon.Domain.Models.Employees;

    public class EmployeeSkillFactory : IEmployeeSkillFactory
    {
        private int employeeId;
        private string skillName = default!;
        private int skillLevel = 1;

        public IEmployeeSkillFactory WithEmployeeId(int employeeId)
        {
            this.employeeId = employeeId;
            return this;
        }

        public IEmployeeSkillFactory WithSkillName(string skillName)
        {
            this.skillName = skillName;
            return this;
        }

        public IEmployeeSkillFactory WithSkillLevel(int skillLevel)
        {
            this.skillLevel = skillLevel;
            return this;
        }

        public EmployeeSkill Build()
            => new EmployeeSkill(
                this.employeeId,
                this.skillName,
                this.skillLevel);
    }
}
