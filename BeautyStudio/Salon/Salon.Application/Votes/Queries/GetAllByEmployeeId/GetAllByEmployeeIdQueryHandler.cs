namespace Salon.Application.Votes.Queries.GetAllByEmployeeId
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetAllByEmployeeIdQueryHandler : IRequestHandler<GetAllByEmployeeIdQuery, Result<int>>
    {
        private readonly IVoteRepository voteRepository;

        public GetAllByEmployeeIdQueryHandler(IVoteRepository voteRepository) => this.voteRepository = voteRepository;

        public async Task<Result<int>> Handle(GetAllByEmployeeIdQuery request, CancellationToken cancellationToken)
            => await this.voteRepository.GetTotalScoreByEmployee(request.EmployeeId, cancellationToken);
    }
}
