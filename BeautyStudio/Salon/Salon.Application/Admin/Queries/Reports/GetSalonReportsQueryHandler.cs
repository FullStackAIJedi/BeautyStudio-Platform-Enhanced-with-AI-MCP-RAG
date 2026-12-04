namespace Salon.Application.Admin.Queries.Reports
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetSalonReportsQueryHandler : IRequestHandler<GetSalonReportsQuery, Result<GetSalonReportsOutputModel>>
    {
        private readonly IReportsRepository reportsRepository; 
        public GetSalonReportsQueryHandler(IReportsRepository reportsRepository) 
            => this.reportsRepository = reportsRepository;

        public async Task<Result<GetSalonReportsOutputModel>> Handle(
            GetSalonReportsQuery request, 
            CancellationToken cancellationToken)
                => await this.reportsRepository.GetSalonReports(
                    request.FromDate, 
                    request.ToDate, 
                    cancellationToken);
    }
}
