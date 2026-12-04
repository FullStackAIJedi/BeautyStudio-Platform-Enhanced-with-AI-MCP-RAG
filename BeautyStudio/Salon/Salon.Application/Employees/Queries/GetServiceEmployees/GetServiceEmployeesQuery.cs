namespace Salon.Application.Employees.Queries.GetServiceEmployees
{
    using System.Collections.Generic;
    using MediatR;

    using Salon.Application.Employees.Queries.Common;
    using SharedKernel.Results;
 
    public class GetServiceEmployeesQuery : 
        IRequest<Result<IEnumerable<EmployeeOutputModel>>>
    {
        public int ServiceId { get; set; }
    }
}
