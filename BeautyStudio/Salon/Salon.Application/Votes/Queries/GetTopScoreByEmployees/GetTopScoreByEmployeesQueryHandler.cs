namespace Salon.Application.Votes.Queries.GetTopScoreByEmployees
{ 
    using MediatR;
    using Salon.Application.Votes.Queries.Common;
    using SharedKernel.Results;

    public class GetTopScoreByEmployeesQueryHandler : IRequestHandler<GetTopScoreByEmployeesQuery, Result<IEnumerable<TopEmployeeScoreOutputModel>>>
    {
        private readonly IVoteRepository voteRepository;

        public GetTopScoreByEmployeesQueryHandler(IVoteRepository voteRepository) => this.voteRepository = voteRepository;

        public async Task<Result<IEnumerable<TopEmployeeScoreOutputModel>>> Handle(GetTopScoreByEmployeesQuery request, CancellationToken cancellationToken)
            => await this.voteRepository.GetTopScoreByEmployees(request.Take, cancellationToken);
    }
}
