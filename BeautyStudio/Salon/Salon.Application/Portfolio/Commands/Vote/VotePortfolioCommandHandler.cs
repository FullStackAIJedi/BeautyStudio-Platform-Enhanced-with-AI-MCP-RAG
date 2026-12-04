namespace Salon.Application.Portfolio.Commands.Vote
{
     
    using MediatR;
    using SharedKernel.Results;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Security;

    public class VotePortfolioCommandHandler : IRequestHandler<VotePortfolioCommand, Result>
    {
        private readonly IPortfolioRepository portfolioRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<VotePortfolioCommandHandler> logger;

        public VotePortfolioCommandHandler(
                    IPortfolioRepository portfolioRepository,
                    ICurrentUser currentUser,
                    ILogger<VotePortfolioCommandHandler> logger)
        {
            this.portfolioRepository = portfolioRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(VotePortfolioCommand request, CancellationToken cancellationToken)
        {
            var itemResult = await this.portfolioRepository.Find(request.PortfolioItemId, cancellationToken);
            if (itemResult.IsFailure) return itemResult;

            var item = itemResult.Value;
            item.ApplyVote(this.currentUser.UserId, request.Vote);

            await this.portfolioRepository.Save(item, cancellationToken);

            this.logger.LogInformation(
                 "Portfolio vote recorded. UserId: {UserId}, PortfolioItemId: {PortfolioItemId}, Vote: {Vote}",
                 this.currentUser.UserId,
                 request.PortfolioItemId,
                 request.Vote);

            return Result.Success();
        }
    }
}
