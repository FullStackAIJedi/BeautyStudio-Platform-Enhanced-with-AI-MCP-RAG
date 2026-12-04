namespace Shop.Application.Carts.Commands.AddProduct
{
     
    using Shop.Application.Products;
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security; 
    using System.Threading;
    using System.Threading.Tasks;

    public class AddProductToCartCommandHandler : IRequestHandler<AddProductToCartCommand, Result>
    {
        private readonly ICartRepository cartRepository;
        private readonly IProductRepository productRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AddProductToCartCommandHandler> _logger;

        public AddProductToCartCommandHandler(
            ICartRepository cartRepository,
            IProductRepository productRepository,
            ICurrentUser currentUser,
            ILogger<AddProductToCartCommandHandler> logger)
        {
            this.cartRepository = cartRepository;
            this.productRepository = productRepository;
            this.currentUser = currentUser;
            _logger = logger;
        }

        public async Task<Result> Handle(AddProductToCartCommand request, CancellationToken cancellationToken)
        {
            var productResult = await this.productRepository.Find(request.ProductId, cancellationToken);
            if (productResult.IsFailure) return productResult;

            var product = productResult.Value;
            if (product.Stock < request.Quantity)
                return Result.Failure(Error.Validation("Cart.NotEnoughStock", "Not enough stock available."));

            var userId = this.currentUser.UserId;
            var cartResult = await this.cartRepository.FindActiveByUser(this.currentUser.UserId, cancellationToken);

            if (cartResult.IsFailure)
            {
                cartResult = await this.cartRepository.CreateForUser(this.currentUser.UserId, cancellationToken);
                if (cartResult.IsFailure) return cartResult;
            }

            var cart = cartResult.Value;
            cart.AddProduct(product.Id, product.Name, product.Price, request.Quantity);

            var saveResult = await this.cartRepository.Save(cart, cancellationToken);
            if (saveResult.IsFailure) return saveResult;
            
            this._logger.LogInformation(
                "Product added to cart. ActorUserId: {ActorUserId}, ProductId: {ProductId}, CartId: {CartId}, Quantity: {Quantity}",
                userId,
                product.Id,
                cart.Id,
                request.Quantity);

            return Result.Success();
        }
    }
}
