namespace Salon.Application.Appointments.Commands.Create
{ 
    using MediatR;
    using SharedKernel.Results;

    public class CreateAppointmentCommand : IRequest<Result<CreateAppointmentOutputModel>>
    {
        public int ClientId { get; set; }
        public int EmployeeId { get; set; }
        public int ServiceId { get; set; }
        public int LocationId { get; set; }
        public DateTime StartAt { get; set; }
        public string? Notes { get; set; }
    }
}
