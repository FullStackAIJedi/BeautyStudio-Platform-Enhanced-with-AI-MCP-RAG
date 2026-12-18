namespace Salon.Application.Employees.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class EmployeeDetailsQuery : 
        IRequest<Result<EmployeeDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
