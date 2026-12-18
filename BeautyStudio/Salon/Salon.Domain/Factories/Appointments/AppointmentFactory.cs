namespace Salon.Domain.Factories.Appointments
{
    using Salon.Domain.Models.Appointments;

    public class AppointmentFactory : IAppointmentFactory
    {
        private int clientId;
        private int employeeId;
        private int serviceId;
        private int locationId;
        private int locationServiceId;
        private decimal price;
        private int durationMinutes;
        private DateTime startAt;
        private string? notes;

        public IAppointmentFactory WithClient(int clientId) { this.clientId = clientId; return this; }
        public IAppointmentFactory WithEmployee(int employeeId) { this.employeeId = employeeId; return this; }
        public IAppointmentFactory WithService(int serviceId) { this.serviceId = serviceId; return this; }
        public IAppointmentFactory WithLocation(int locationId) { this.locationId = locationId; return this; }
        public IAppointmentFactory WithLocationService(int locationServiceId) { this.locationServiceId = locationServiceId; return this; }
        public IAppointmentFactory WithPrice(decimal price) { this.price = price; return this; }
        public IAppointmentFactory WithDuration(int durationMinutes) { this.durationMinutes = durationMinutes; return this; }
        public IAppointmentFactory WithStartAt(DateTime startAt) { this.startAt = startAt; return this; }
        public IAppointmentFactory WithNotes(string? notes) { this.notes = notes; return this; }

        public Appointment Build()
            => new Appointment(
                this.clientId,
                this.employeeId,
                this.locationId,
                this.serviceId,
                this.locationServiceId,
                this.price,
                this.durationMinutes,
                this.startAt,
                this.notes);
    }
}