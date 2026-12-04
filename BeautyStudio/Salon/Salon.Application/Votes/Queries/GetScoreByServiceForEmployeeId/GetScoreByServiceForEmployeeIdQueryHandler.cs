namespace Salon.Application.Votes.Queries.GetScoreByServiceForEmployeeId
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetScoreByServiceForEmployeeIdQueryHandler : IRequestHandler<GetScoreByServiceForEmployeeIdQuery, Result<int>>
    {
        private readonly IVoteRepository voteRepository;

        public GetScoreByServiceForEmployeeIdQueryHandler(IVoteRepository voteRepository) => this.voteRepository = voteRepository;

        public async Task<Result<int>> Handle(GetScoreByServiceForEmployeeIdQuery request, CancellationToken cancellationToken)
            => await this.voteRepository.GetScoreByServiceForEmployee(request.ServiceId, request.EmployeeId, cancellationToken);
    }
}
