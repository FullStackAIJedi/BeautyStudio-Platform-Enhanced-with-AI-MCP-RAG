namespace Salon.Application.Employees.Commands.RemoveEmployeeFromService
{ 
    using MediatR;
    using SharedKernel.Results;

    public class RemoveEmployeeFromServiceCommand : IRequest<Result>
    {
        public int ServiceId { get; set; }
        public int EmployeeId { get; set; }
    }
}
