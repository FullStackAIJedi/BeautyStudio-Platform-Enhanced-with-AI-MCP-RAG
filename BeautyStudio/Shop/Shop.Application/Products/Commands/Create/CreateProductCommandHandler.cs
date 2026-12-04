namespace Shop.Application.Products.Commands.Create
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;
    using Shop.Domain.Factories.Products;

    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<CreateProductOutputModel>>
    {
        private readonly IProductRepository productRepository;
        private readonly IProductFactory productFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateProductCommandHandler> logger;

        public CreateProductCommandHandler(
            IProductRepository productRepository,
            IProductFactory productFactory,
            ICurrentUser currentUser,
            ILogger<CreateProductCommandHandler> logger)
        {
            this.productRepository = productRepository;
            this.productFactory = productFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<CreateProductOutputModel>> Handle(
            CreateProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = this.productFactory
                .WithName(request.Name)
                .WithDescription(request.Description)
                .WithPrice(request.Price)
                .WithStock(request.Stock)
                .Build();

            await this.productRepository.Save(product, cancellationToken);

            this.logger.LogInformation(
                "Product created. ActorUserId: {ActorUserId}, ProductId: {ProductId}",
                this.currentUser.UserId,
                product.Id);

            return Result<CreateProductOutputModel>.Success(
                new CreateProductOutputModel(product.Id));
        }
    }
}
