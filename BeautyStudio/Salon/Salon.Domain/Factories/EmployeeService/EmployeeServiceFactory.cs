namespace Salon.Domain.Factories.EmployeeService
{
    using Salon.Domain.Models.Employees;   
    public class EmployeeServiceFactory : IEmployeeServiceFactory
    {
        private int employeeId;
        private int serviceId;

        public IEmployeeServiceFactory WithEmployeeId(int employeeId)
        {
            this.employeeId = employeeId;
            return this;
        }

        public IEmployeeServiceFactory WithServiceId(int serviceId)
        {
            this.serviceId = serviceId;
            return this;
        }

        public EmployeeService Build()
        {
            return new EmployeeService(
                this.employeeId,
                this.serviceId);
        }
    }
}
