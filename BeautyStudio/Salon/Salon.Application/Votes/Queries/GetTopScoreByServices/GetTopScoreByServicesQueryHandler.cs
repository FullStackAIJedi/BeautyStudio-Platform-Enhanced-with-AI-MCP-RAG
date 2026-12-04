namespace Salon.Application.Votes.Queries.GetTopScoreByServices
{ 
    using MediatR;
    using Salon.Application.Votes.Queries.Common;
    using SharedKernel.Results;

    public class GetTopScoreByServicesQueryHandler : IRequestHandler<GetTopScoreByServicesQuery, Result<IEnumerable<TopServiceScoreOutputModel>>>
    {
        private readonly IVoteRepository voteRepository;

        public GetTopScoreByServicesQueryHandler(IVoteRepository voteRepository) => this.voteRepository = voteRepository;

        public async Task<Result<IEnumerable<TopServiceScoreOutputModel>>> Handle(GetTopScoreByServicesQuery request, CancellationToken cancellationToken)
            => await this.voteRepository.GetTopScoreByServices(request.Take, cancellationToken);
    }
}
