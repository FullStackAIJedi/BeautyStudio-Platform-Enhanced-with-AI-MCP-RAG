namespace Salon.Domain.Events
{
    using SharedKernel.Domain.Abstractions;

    public class AppointmentCreatedEvent : IDomainEvent
    {
        public AppointmentCreatedEvent(int appointmentId) => this.AppointmentId = appointmentId;
        public int AppointmentId { get; }
    }
}
