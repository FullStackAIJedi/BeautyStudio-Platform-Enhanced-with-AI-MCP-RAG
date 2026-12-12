namespace Salon.Application.Portfolio.Commands.Create
{
    using Microsoft.Extensions.Logging; 
    using MediatR;
 
    using Salon.Domain.Factories.Portfolio;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreatePortfolioItemCommandHandler : 
        IRequestHandler<CreatePortfolioItemCommand, Result<CreatePortfolioItemOutputModel>>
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

        public async Task<Result<CreatePortfolioItemOutputModel>> Handle(
            CreatePortfolioItemCommand request, 
            CancellationToken cancellationToken)
        {
            var item = portfolioFactory
                .WithEmployee(currentUser.UserId)
                .WithService(request.ServiceId)
                .WithLocation(request.LocationId)
                .WithTitle(request.Title)
                .WithDescription(request.Description)
                .WithImageUrl1(request.ImageUrl1)
                .WithImageUrl2(request.ImageUrl2)
                .WithImageUrl3(request.ImageUrl3)
                .WithImageUrl4(request.ImageUrl4)
                .WithImageUrl5(request.ImageUrl5)
                .WithImageUrl6(request.ImageUrl6) 
                .WithServiceDate(request.ServiceDate)
                .WithTags(request.TagIds)
                .Build();

            await portfolioRepository.Save(item, cancellationToken);

            _logger.LogInformation(
                "Portfolio item created. ActorUserId: {ActorUserId}, PortfolioItemId: " +
                "{PortfolioItemId}, ServiceId: {ServiceId}, LocationId: {LocationId}",
                currentUser.UserId,
                item.Id,
                request.ServiceId,
                request.LocationId);

            return Result<CreatePortfolioItemOutputModel>.Success(new CreatePortfolioItemOutputModel(item.Id));
        }
    }
}
