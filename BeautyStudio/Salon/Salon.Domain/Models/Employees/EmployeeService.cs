namespace Salon.Domain.Models.Employees
{
    using Salon.Domain.Models.Services;
    using SharedKernel.Models;

    public class EmployeeService : Entity<int>
    {
        internal EmployeeService(
            int employeeId,
            int serviceId)
        {
            EmployeeId = employeeId;
            ServiceId = serviceId;
        }

        private EmployeeService() {}

        public int EmployeeId { get; private set; } 
        public int ServiceId { get; private set; } 
        public Employee Employee { get; private set; } = default!; 
        public Service Service { get; private set; } = default!; 
    }
}
