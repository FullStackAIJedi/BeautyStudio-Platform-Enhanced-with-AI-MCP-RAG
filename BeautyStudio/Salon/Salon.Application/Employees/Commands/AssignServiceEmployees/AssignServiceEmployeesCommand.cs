namespace Salon.Application.Employees.Commands.AssignEmployeesToService
{ 
    using MediatR;

    using SharedKernel.Results;
    using System.Collections.Generic;

    public class AssignServiceEmployeesCommand : IRequest<Result>
    {
        public int ServiceId { get; set; }
        public List<int> EmployeeIds { get; set; } = new();
    }
}
