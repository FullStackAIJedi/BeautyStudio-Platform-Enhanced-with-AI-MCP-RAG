namespace Salon.Domain.Factories.Employees.EmployeeSkillFactory
{
    using Salon.Domain.Models.Employees;

    public interface IEmployeeSkillFactory
    {
        IEmployeeSkillFactory WithEmployeeId(int employeeId); 
        IEmployeeSkillFactory WithSkillName(string skillName); 
        IEmployeeSkillFactory WithSkillLevel(int skillLevel); 
        EmployeeSkill Build();
    } 
}
