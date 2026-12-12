namespace Salon.Application.Employees.Commands.CreatePortfolioItem
{
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;

    using Salon.Domain.Factories.Portfolio;  
    using SharedKernel.Results;

    public class CreatePortfolioItemCommandHandler
        : IRequestHandler<CreatePortfolioItemCommand, Result<int>>
    {
        private readonly IPortfolioItemFactory factory;
        private readonly IEmployeeRepository repository;

        public CreatePortfolioItemCommandHandler(
            IPortfolioItemFactory factory,
            IEmployeeRepository repository)
        {
            this.factory = factory;
            this.repository = repository;
        }

        public async Task<Result<int>> Handle(
            CreatePortfolioItemCommand request,
            CancellationToken cancellationToken)
        {
            var item = factory
                .WithEmployee(request.EmployeeId)
                .WithService(request.ServiceId)
                .WithTitle(request.Title)
                .WithDescription(request.Description)
                .WithLocation(request.LocationId)
                .WithImageUrl1(request.ImageUrl1)
                .WithImageUrl2(request.ImageUrl2)
                .WithImageUrl3(request.ImageUrl3)
                .WithImageUrl4(request.ImageUrl4)
                .WithImageUrl5(request.ImageUrl5)
                .WithImageUrl6(request.ImageUrl6)
                .WithServiceDate(request.ServiceDate)
                .WithTags(request.TagIds)
                .Build();

            await repository.AddAsync(
                item,
                cancellationToken); 

            return Result<int>.Success(item.Id);
        }
    }
}
