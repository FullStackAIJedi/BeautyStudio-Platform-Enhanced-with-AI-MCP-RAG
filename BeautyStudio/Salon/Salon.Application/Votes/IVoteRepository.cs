namespace Salon.Application.Votes
{ 
    using Salon.Application.Votes.Queries.Common;
    using Salon.Domain.Models.Votes;
    using SharedKernel.Results;
    using System.Collections.Generic;

    public interface IVoteRepository
    {
        Task<Result<bool>> HasVotedForAppointment(int appointmentId, CancellationToken cancellationToken = default);
        Task<Result<bool>> HasPaidForAppointment(int clientId, int appointmentId, CancellationToken cancellationToken = default);
        Task<Result> Save(Vote vote, CancellationToken cancellationToken = default);
        Task<Result<int>> GetTotalScoreByService(int serviceId, CancellationToken cancellationToken = default);
        Task<Result<int>> GetScoreByServiceForEmployee(int serviceId, int employeeId, CancellationToken cancellationToken = default);
        Task<Result<int>> GetTotalScoreByEmployee(int employeeId, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TopServiceScoreOutputModel>>> GetTopScoreByServices(int take, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TopEmployeeScoreOutputModel>>> GetTopScoreByEmployees(int take, CancellationToken cancellationToken = default);
    }
}
