namespace Salon.Application.Appointments.Commands.Create
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Domain.Factories.Appointments;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, Result<CreateAppointmentOutputModel>>
    {
        private readonly IAppointmentRepository appointmentRepository;
        private readonly IAppointmentFactory appointmentFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateAppointmentCommandHandler> logger;

        public CreateAppointmentCommandHandler(
            IAppointmentRepository appointmentRepository,
            IAppointmentFactory appointmentFactory,
            ICurrentUser currentUser,
            ILogger<CreateAppointmentCommandHandler> logger)
        {
            this.appointmentRepository = appointmentRepository;
            this.appointmentFactory = appointmentFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<CreateAppointmentOutputModel>> Handle(
            CreateAppointmentCommand request,
            CancellationToken cancellationToken)
        {
            var appointment = this.appointmentFactory
                .WithClient(request.ClientId)
                .WithEmployee(request.EmployeeId)
                .WithService(request.ServiceId)
                .WithLocation(request.LocationId)
                .WithStartAt(request.StartAt)
                .WithNotes(request.Notes)
                .Build();

            await this.appointmentRepository.Save(appointment, cancellationToken);

            this.logger.LogInformation(
                "Appointment created. ActorUserId: {ActorUserId}, AppointmentId: {AppointmentId}, ClientId: {ClientId}, EmployeeId: {EmployeeId}, ServiceId: {ServiceId}, LocationId: {LocationId}, StartAt: {StartAt}",
                this.currentUser.UserId,
                appointment.Id,
                request.ClientId,
                request.EmployeeId,
                request.ServiceId,
                request.LocationId,
                request.StartAt);

            return Result<CreateAppointmentOutputModel>.Success(
                new CreateAppointmentOutputModel(appointment.Id));
        }
    }
}
