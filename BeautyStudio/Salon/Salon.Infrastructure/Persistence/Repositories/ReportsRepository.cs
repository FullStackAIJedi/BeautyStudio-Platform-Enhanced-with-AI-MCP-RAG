namespace Salon.Infrastructure.Persistence.Repositories
{
    using global::Salon.Application.Admin;
    using global::Salon.Application.Admin.Queries.Reports;
    using Microsoft.EntityFrameworkCore; 
    using SharedKernel.Results;
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    internal class ReportsRepository : IReportsRepository
    {
        private readonly SalonDbContext db;

        public ReportsRepository(SalonDbContext db) => this.db = db;

        public async Task<Result<GetSalonReportsOutputModel>> GetSalonReports(
            DateTime? fromDate, 
            DateTime? toDate, 
            CancellationToken cancellationToken = default)
        {
            var query = this.db.Appointments.AsQueryable();
            if (fromDate.HasValue) query = query.Where(a => a.StartAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(a => a.StartAt <= toDate.Value);

            var total = await query.CountAsync(cancellationToken);
            var completed = await query.CountAsync(a => a.Status == 4, cancellationToken);
            var cancelled = await query.CountAsync(a => a.Status == 5, cancellationToken);

            return Result<GetSalonReportsOutputModel>.Success(new GetSalonReportsOutputModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                TotalAppointments = total,
                CompletedAppointments = completed,
                CancelledAppointments = cancelled,
                PendingAppointments = total - completed - cancelled,
                TotalClients = await this.db.Clients.CountAsync(cancellationToken),
                TotalEmployees = await this.db.Employees.CountAsync(cancellationToken),
                TotalPortfolioItems = await this.db.PortfolioItems.CountAsync(cancellationToken),
                TotalVotes = await this.db.Votes.SumAsync(v => v.Score, cancellationToken)
            });
        }

        public async Task<Result<GetFinancialReportsOutputModel>> GetFinancialReports(
            DateTime? fromDate, 
            DateTime? toDate, 
            CancellationToken cancellationToken = default)
        {
            var query = this.db.Appointments.AsQueryable();
            if (fromDate.HasValue) query = query.Where(a => a.StartAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(a => a.StartAt <= toDate.Value);

            var completed = await query.CountAsync(a => a.Status == 4, cancellationToken);

            return Result<GetFinancialReportsOutputModel>.Success(new GetFinancialReportsOutputModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                TotalTransactions = completed,
                TotalRevenue = 0,  
                NetRevenue = 0,
                TotalExpenses = 0,
                NetProfit = 0,
                ProfitMarginPercent = 0
            });
        }
    }
}
