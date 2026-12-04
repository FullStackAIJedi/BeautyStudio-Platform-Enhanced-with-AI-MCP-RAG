namespace Salon.Application.Votes.Queries.GetAllByServiceId
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetAllByServiceIdQueryHandler : IRequestHandler<GetAllByServiceIdQuery, Result<int>>
    {
        private readonly IVoteRepository voteRepository;

        public GetAllByServiceIdQueryHandler(IVoteRepository voteRepository) => this.voteRepository = voteRepository;

        public async Task<Result<int>> Handle(GetAllByServiceIdQuery request, CancellationToken cancellationToken)
            => await this.voteRepository.GetTotalScoreByService(request.ServiceId, cancellationToken);
    }
}
