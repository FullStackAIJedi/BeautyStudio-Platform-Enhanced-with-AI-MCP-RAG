namespace Shop.Application.Products.Commands.Edit
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class EditProductCommandHandler : IRequestHandler<EditProductCommand, Result>
    {
        private readonly IProductRepository productRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<EditProductCommandHandler> logger;

        public EditProductCommandHandler(
            IProductRepository productRepository,
            ICurrentUser currentUser,
            ILogger<EditProductCommandHandler> logger)
        {
            this.productRepository = productRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            EditProductCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await this.productRepository.Find(
                request.Id,
                cancellationToken);

            if (findResult.IsFailure)
                return findResult;

            var product = findResult.Value;

            product.UpdateName(request.Name)
                   .UpdateDescription(request.Description)
                   .UpdatePrice(request.Price)
                   .UpdateStock(request.Stock);

            await this.productRepository.Save(
                product,
                cancellationToken);

            this.logger.LogInformation(
                "Product updated. ActorUserId: {ActorUserId}, ProductId: {ProductId}",
                this.currentUser.UserId,
                product.Id);

            return Result.Success();
        }
    }
}
