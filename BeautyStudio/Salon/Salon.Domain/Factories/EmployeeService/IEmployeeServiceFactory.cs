namespace Salon.Domain.Factories.EmployeeService
{
    using Salon.Domain.Models.Services;

    public interface IEmployeeServiceFactory
    {
        IEmployeeServiceFactory WithEmployeeId(int employeeId);
        IEmployeeServiceFactory WithServiceId(int serviceId);

        EmployeeService Build();
    }
}
