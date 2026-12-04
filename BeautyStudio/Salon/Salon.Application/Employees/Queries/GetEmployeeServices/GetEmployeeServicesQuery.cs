namespace Salon.Application.Employees.Queries.GetEmployeeServices
{ 
    using MediatR;

    using Salon.Application.Services.Queries.Common;
    using SharedKernel.Results;

    public class GetEmployeeServicesQuery : 
        IRequest<Result<IEnumerable<ServiceOutputModel>>>
    {
        public int EmployeeId { get; set; }
    }
}
