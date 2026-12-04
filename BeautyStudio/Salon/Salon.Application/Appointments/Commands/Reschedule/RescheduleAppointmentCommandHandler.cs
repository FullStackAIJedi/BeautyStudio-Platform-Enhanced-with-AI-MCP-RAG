namespace Salon.Application.Appointments.Commands.Reschedule
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class RescheduleAppointmentCommandHandler : IRequestHandler<RescheduleAppointmentCommand, Result>
    {
        private readonly IAppointmentRepository appointmentRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<RescheduleAppointmentCommandHandler> logger;

        public RescheduleAppointmentCommandHandler(
                    IAppointmentRepository appointmentRepository,
                    ICurrentUser currentUser,
                    ILogger<RescheduleAppointmentCommandHandler> logger)
        {
            this.appointmentRepository = appointmentRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            RescheduleAppointmentCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await this.appointmentRepository.Find(
                request.Id,
                cancellationToken);

            if (findResult.IsFailure)
                return findResult;

            var appointment = findResult.Value;
            appointment.Reschedule(request.NewStartAt);

            await this.appointmentRepository.Save(
                appointment,
                cancellationToken);

            this.logger.LogInformation(
                "Appointment rescheduled. ActorUserId: {ActorUserId}, AppointmentId: {AppointmentId}, NewStartAt: {NewStartAt}",
                this.currentUser.UserId,
                appointment.Id,
                request.NewStartAt);

            return Result.Success();
        }
    }
}
