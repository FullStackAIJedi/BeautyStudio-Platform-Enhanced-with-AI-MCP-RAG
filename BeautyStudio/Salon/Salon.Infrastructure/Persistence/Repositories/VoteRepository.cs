namespace Salon.Infrastructure.Persistence.Repositories
{
    using global::Salon.Application.Votes;
    using global::Salon.Application.Votes.Queries.Common;
    using global::Salon.Domain.Models.Votes;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
 
    using SharedKernel.Results;
  
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    internal class VoteRepository : IVoteRepository
    {
        private readonly SalonDbContext db;
        private readonly ILogger<VoteRepository> _logger;

        public VoteRepository(SalonDbContext db, ILogger<VoteRepository> logger)
        {
            this.db = db;
            _logger = logger;
        }

        public async Task<Result<bool>> HasVotedForAppointment(int appointmentId, CancellationToken cancellationToken = default)
            => Result<bool>.Success(await this.db.Votes.AnyAsync(v => v.AppointmentId == appointmentId, cancellationToken));

        public async Task<Result<bool>> HasPaidForAppointment(int clientId, int appointmentId, CancellationToken cancellationToken = default)
        {
            var hasPaid = await this.db.Appointments.AnyAsync(a => a.Id == appointmentId && a.ClientId == clientId && a.Status == 4, cancellationToken);
            return Result<bool>.Success(hasPaid);
        }

        public async Task<Result> Save(Vote vote, CancellationToken cancellationToken = default)
        {
            this.db.Votes.Add(vote);
            await this.db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<int>> GetTotalScoreByService(int serviceId, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.db.Votes.Where(v => v.ServiceId == serviceId).SumAsync(v => v.Score, cancellationToken));

        public async Task<Result<int>> GetScoreByServiceForEmployee(int serviceId, int employeeId, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.db.Votes.Where(v => v.ServiceId == serviceId && v.EmployeeId == employeeId).SumAsync(v => v.Score, cancellationToken));

        public async Task<Result<int>> GetTotalScoreByEmployee(int employeeId, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.db.Votes.Where(v => v.EmployeeId == employeeId).SumAsync(v => v.Score, cancellationToken));

        public async Task<Result<IEnumerable<TopServiceScoreOutputModel>>> GetTopScoreByServices(int take, CancellationToken cancellationToken = default)
        {
            var result = await this.db.Votes
                .GroupBy(v => v.ServiceId)
                .Select(g => new TopServiceScoreOutputModel
                {
                    ServiceId = g.Key,
                    ServiceName = this.db.Services.Where(s => s.Id == g.Key).Select(s => s.Name).FirstOrDefault()!,
                    TotalScore = g.Sum(v => v.Score)
                })
                .OrderByDescending(x => x.TotalScore)
                .Take(take)
                .ToListAsync(cancellationToken);
            return Result<IEnumerable<TopServiceScoreOutputModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<TopEmployeeScoreOutputModel>>> GetTopScoreByEmployees(int take, CancellationToken cancellationToken = default)
        {
            var result = await this.db.Votes
                .GroupBy(v => v.EmployeeId)
                .Select(g => new TopEmployeeScoreOutputModel
                {
                    EmployeeId = g.Key,
                    EmployeeName = this.db.Employees.Where(e => e.Id == g.Key).Select(e => e.FirstName + " " + e.LastName).FirstOrDefault()!,
                    TotalScore = g.Sum(v => v.Score)
                })
                .OrderByDescending(x => x.TotalScore)
                .Take(take)
                .ToListAsync(cancellationToken);
            return Result<IEnumerable<TopEmployeeScoreOutputModel>>.Success(result);
        }
    }
}
