namespace Salon.Application.Appointments.Queries.MyAppointments
{
     
    using MediatR;
    using Salon.Application.Appointments.Queries.Common;
    using Salon.Domain.Specifications.Appointments;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class MyAppointmentsQueryHandler : IRequestHandler<MyAppointmentsQuery, Result<MyAppointmentsOutputModel>>
    {
        private const int AppointmentsPerPage = 10;
        private readonly IAppointmentRepository appointmentRepository;
        private readonly ICurrentUser currentUser;

        public MyAppointmentsQueryHandler(IAppointmentRepository appointmentRepository, ICurrentUser currentUser)
        {
            this.appointmentRepository = appointmentRepository;
            this.currentUser = currentUser;
        }

        public async Task<Result<MyAppointmentsOutputModel>> Handle(MyAppointmentsQuery request, CancellationToken cancellationToken)
        {
            var spec = new AppointmentByUserSpecification(this.currentUser.UserId);
            var skip = (request.Page - 1) * AppointmentsPerPage;

            var listingsResult = await this.appointmentRepository.GetListings<AppointmentOutputModel>(spec, skip, AppointmentsPerPage, cancellationToken);
            var totalResult = await this.appointmentRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) return Result<MyAppointmentsOutputModel>.Failure(listingsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<MyAppointmentsOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / AppointmentsPerPage);

            return Result<MyAppointmentsOutputModel>.Success(new MyAppointmentsOutputModel(listingsResult.Value, request.Page, totalPages));
        }
    }
}
