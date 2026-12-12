namespace Salon.Application.Employees.Queries.GetEmployeeSkills
{
    using MediatR;
    using SharedKernel.Results;

    public class GetEmployeeSkillsQueryHandler
        : IRequestHandler<GetEmployeeSkillsQuery, Result<EmployeeSkillsOutputModel>>
    {
        private readonly IEmployeeRepository employeeRepository;

        private const int PageSize = 10;  
        public GetEmployeeSkillsQueryHandler(
            IEmployeeRepository employeeRepository)
                => this.employeeRepository = employeeRepository;
         
        public async Task<Result<EmployeeSkillsOutputModel>> Handle(
            GetEmployeeSkillsQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);

            var output = await this.employeeRepository.GetEmployeeSkills(
                page,
                PageSize,
                request.Search,
                cancellationToken);

            return Result<EmployeeSkillsOutputModel>.Success(output);
        }
    }
}
