namespace Salon.Application.Appointments.Queries.MyAppointments
{ 
    using MediatR;
    using SharedKernel.Results;

    public class MyAppointmentsQuery : IRequest<Result<MyAppointmentsOutputModel>>
    {
        public int Page { get; set; } = 1;
    }
}
