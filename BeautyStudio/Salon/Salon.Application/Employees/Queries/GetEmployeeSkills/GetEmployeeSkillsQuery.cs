namespace Salon.Application.Employees.Queries.GetEmployeeSkills;

using MediatR;
using SharedKernel.Results;

public class GetEmployeeSkillsQuery
    : IRequest<Result<EmployeeSkillsOutputModel>>
{
    public GetEmployeeSkillsQuery( 
        int page,
        string? search = null)
    { 
        Page = page;
        Search = search;
    }
     
    public int Page { get; }
    public string? Search { get; }
}