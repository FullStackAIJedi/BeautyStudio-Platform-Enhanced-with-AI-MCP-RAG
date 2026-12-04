namespace Salon.Application.Appointments.Commands.Reschedule
{ 
    using MediatR;
    using SharedKernel.Results;
    using System;

    public class RescheduleAppointmentCommand : IRequest<Result>
    {
        public int Id { get; set; }
        public DateTime NewStartAt { get; set; }
    }
}
