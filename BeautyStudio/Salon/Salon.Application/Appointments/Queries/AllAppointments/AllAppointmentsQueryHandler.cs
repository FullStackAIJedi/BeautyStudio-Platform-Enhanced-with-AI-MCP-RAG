namespace Salon.Application.Appointments.Queries.AllAppointments
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Appointments.Queries.Common;
    using Salon.Domain.Specifications.Appointments;
    using SharedKernel.Results;

    public class AllAppointmentsQueryHandler : IRequestHandler<AllAppointmentsQuery, Result<AllAppointmentsOutputModel>>
    {
        private const int AppointmentsPerPage = 20;
        private readonly IAppointmentRepository appointmentRepository; 

        public AllAppointmentsQueryHandler(
            IAppointmentRepository appointmentRepository, 
            ILogger<AllAppointmentsQueryHandler> logger)
                => this.appointmentRepository = appointmentRepository; 
       
        public async Task<Result<AllAppointmentsOutputModel>> Handle(AllAppointmentsQuery request, CancellationToken cancellationToken)
        {
            var spec = new AppointmentByDateRangeSpecification(request.FromDate, request.ToDate)
                .And(new AppointmentByEmployeeSpecification(request.EmployeeId));

            var skip = (request.Page - 1) * AppointmentsPerPage;

            var listingsResult = await this.appointmentRepository.GetListings<AppointmentOutputModel>(spec, skip, AppointmentsPerPage, cancellationToken);
            var totalResult = await this.appointmentRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) return Result<AllAppointmentsOutputModel>.Failure(listingsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<AllAppointmentsOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / AppointmentsPerPage);

            return Result<AllAppointmentsOutputModel>.Success(new AllAppointmentsOutputModel(listingsResult.Value, request.Page, totalPages));
        }
    }
}
