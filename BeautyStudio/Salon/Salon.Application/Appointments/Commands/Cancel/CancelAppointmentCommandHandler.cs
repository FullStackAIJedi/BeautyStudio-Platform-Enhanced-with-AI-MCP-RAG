namespace Salon.Application.Appointments.Commands.Cancel
{ 
    using MediatR;
    using SharedKernel.Results;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Security;

    public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, Result>
    {
        private readonly IAppointmentRepository appointmentRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CancelAppointmentCommandHandler> logger;

        public CancelAppointmentCommandHandler(
            IAppointmentRepository appointmentRepository,
            ICurrentUser currentUser,
            ILogger<CancelAppointmentCommandHandler> logger)
        {
            this.appointmentRepository = appointmentRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            CancelAppointmentCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await this.appointmentRepository.Find(
                request.Id,
                cancellationToken);

            if (findResult.IsFailure)
                return findResult;

            var appointment = findResult.Value;
            appointment.Cancel();

            await this.appointmentRepository.Save(
                appointment,
                cancellationToken);

            this.logger.LogInformation(
                "Appointment cancelled. ActorUserId: {ActorUserId}, AppointmentId: {AppointmentId}",
                this.currentUser.UserId,
                appointment.Id);

            return Result.Success();
        }
    }
}
