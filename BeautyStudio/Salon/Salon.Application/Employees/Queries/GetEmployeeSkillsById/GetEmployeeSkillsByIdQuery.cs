namespace Salon.Application.Employees.Queries.GetEmployeeSkillsById
{
    using MediatR; 

    using Salon.Application.Employees.Queries.GetEmployeeSkills;
    using SharedKernel.Results;

    public class GetEmployeeSkillsByIdQuery
        : IRequest<Result<EmployeeSkillsByIdOutputModel>>
    {
        public int EmployeeId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public string? Search { get; set; }
    }
}