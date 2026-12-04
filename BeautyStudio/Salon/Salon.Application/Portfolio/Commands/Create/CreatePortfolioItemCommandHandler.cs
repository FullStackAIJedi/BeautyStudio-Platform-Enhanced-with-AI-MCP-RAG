namespace Salon.Application.Portfolio.Commands.Create
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Domain.Factories.Portfolio;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreatePortfolioItemCommandHandler : IRequestHandler<CreatePortfolioItemCommand, Result<CreatePortfolioItemOutputModel>>
    {
        private readonly IPortfolioRepository portfolioRepository;
        private readonly IPortfolioItemFactory portfolioFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreatePortfolioItemCommandHandler> _logger;

        public CreatePortfolioItemCommandHandler(
            IPortfolioRepository portfolioRepository,
            IPortfolioItemFactory portfolioFactory,
            ICurrentUser currentUser,
            ILogger<CreatePortfolioItemCommandHandler> logger)
        {
            this.portfolioRepository = portfolioRepository;
            this.portfolioFactory = portfolioFactory;
            this.currentUser = currentUser;
            _logger = logger;
        }

        public async Task<Result<CreatePortfolioItemOutputModel>> Handle(CreatePortfolioItemCommand request, CancellationToken cancellationToken)
        {  
            var item = this.portfolioFactory
                .WithEmployee(this.currentUser.UserId)
                .WithService(request.ServiceId)
                .WithLocation(request.LocationId)
                .WithTitle(request.Title)
                .WithDescription(request.Description)
                .WithImageUrl(request.ImageUrl)
                .WithThumbnailUrl(request.ThumbnailUrl)
                .WithServiceDate(request.ServiceDate)
                .WithTags(request.TagIds)
                .Build();

            await this.portfolioRepository.Save(item, cancellationToken);

            this._logger.LogInformation(
                "Portfolio item created. ActorUserId: {ActorUserId}, PortfolioItemId: {PortfolioItemId}, ServiceId: {ServiceId}, LocationId: {LocationId}",
                this.currentUser.UserId,
                item.Id,
                request.ServiceId,
                request.LocationId);

            return Result<CreatePortfolioItemOutputModel>.Success(new CreatePortfolioItemOutputModel(item.Id));
        }
    }
}
