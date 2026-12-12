namespace Salon.Application.Employees.Queries.GetEmployeeSkillsById
{
    using MediatR;
    using SharedKernel.Results;

    public class GetEmployeeSkillsByIdQueryHandler
        : IRequestHandler<
            GetEmployeeSkillsByIdQuery,
            Result<EmployeeSkillsByIdOutputModel>>
    {
        private readonly IEmployeeRepository employeeRepository;

        public GetEmployeeSkillsByIdQueryHandler(
            IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        public async Task<Result<EmployeeSkillsByIdOutputModel>> Handle(
            GetEmployeeSkillsByIdQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);

            var output = await employeeRepository.GetEmployeeSkillsById(
                request.EmployeeId,
                page,
                pageSize,
                request.Search,
                cancellationToken);

            return Result<EmployeeSkillsByIdOutputModel>.Success(output);
        }
    }
}