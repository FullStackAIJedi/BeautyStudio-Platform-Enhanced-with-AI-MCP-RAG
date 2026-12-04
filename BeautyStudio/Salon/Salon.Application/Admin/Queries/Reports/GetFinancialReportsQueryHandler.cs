namespace Salon.Application.Admin.Queries.Reports
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetFinancialReportsQueryHandler : IRequestHandler<GetFinancialReportsQuery, Result<GetFinancialReportsOutputModel>>
    {
        private readonly IReportsRepository reportsRepository;
        public GetFinancialReportsQueryHandler(IReportsRepository reportsRepository) 
            => this.reportsRepository = reportsRepository;

        public async Task<Result<GetFinancialReportsOutputModel>> Handle(GetFinancialReportsQuery request, CancellationToken cancellationToken)
            => await this.reportsRepository.GetFinancialReports(
                request.FromDate, 
                request.ToDate, 
                cancellationToken);
    }
}
