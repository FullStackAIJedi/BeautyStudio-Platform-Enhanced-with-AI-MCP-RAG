namespace Salon.Application.Admin
{
    using Salon.Application.Admin.Queries.Reports; 
    using SharedKernel.Results;
    using System;

    public interface IReportsRepository
    {
        Task<Result<GetSalonReportsOutputModel>> GetSalonReports(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
        Task<Result<GetFinancialReportsOutputModel>> GetFinancialReports(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    }
}
