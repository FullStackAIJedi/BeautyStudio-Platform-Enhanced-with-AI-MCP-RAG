namespace Salon.Application.Appointments.Commands.Cancel
{ 
    using MediatR;
    using SharedKernel.Results;

    public class CancelAppointmentCommand : IRequest<Result>
    {
        public int Id { get; set; }
    }
}
