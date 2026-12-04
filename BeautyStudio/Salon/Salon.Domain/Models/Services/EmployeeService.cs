namespace Salon.Domain.Models.Services
{
    using Salon.Domain.Models.Employees;
    using SharedKernel.Models;

    public class EmployeeService : Entity<int>
    {
        internal EmployeeService(int employeeId, int serviceId)
        {
            this.EmployeeId = employeeId;
            this.ServiceId = serviceId;
        }

        private EmployeeService() { }

        public int EmployeeId { get; set; }
        public int ServiceId { get; private set; }

        public Employee Employee { get; private set; } = default!;
        public Service Service { get; private set; } = default!;
    }
}
