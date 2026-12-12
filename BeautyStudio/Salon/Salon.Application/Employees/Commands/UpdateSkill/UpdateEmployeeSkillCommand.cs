namespace Salon.Application.Employees.Commands.UpdateSkill
{
    using MediatR;
    using SharedKernel.Results;

    public class UpdateEmployeeSkillCommand : IRequest<Result>
    {
        public int EmployeeId { get; set; } 
        public int SkillId { get; set; } 
        public string SkillName { get; set; } = default!; 
        public int SkillLevel { get; set; } = 1;
    }
}
