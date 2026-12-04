namespace Shop.Application.Products.Commands.Delete
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
    {
        private readonly IProductRepository productRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeleteProductCommandHandler> logger;

        public DeleteProductCommandHandler(
            IProductRepository productRepository,
            ICurrentUser currentUser,
            ILogger<DeleteProductCommandHandler> logger)
        {
            this.productRepository = productRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            DeleteProductCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.productRepository.Delete(
                request.Id,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Product deleted. ActorUserId: {ActorUserId}, ProductId: {ProductId}",
                this.currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
