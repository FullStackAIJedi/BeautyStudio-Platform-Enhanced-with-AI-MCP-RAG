namespace Shop.Application.Carts.Commands.Checkout
{
     
    using MediatR;
    using SharedKernel.Results;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Security;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class CheckoutCartCommandHandler : IRequestHandler<CheckoutCartCommand, Result>
    {
        private readonly ICartRepository cartRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CheckoutCartCommandHandler> logger;

        public CheckoutCartCommandHandler(
            ICartRepository cartRepository,
            ICurrentUser currentUser,
            ILogger<CheckoutCartCommandHandler> logger)
        {
            this.cartRepository = cartRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(CheckoutCartCommand request, CancellationToken cancellationToken)
        { 
            var cartResult = await this.cartRepository.FindActiveByUser(this.currentUser.UserId, cancellationToken);
            if (cartResult.IsFailure)
                return Result.Failure(Error.NotFound("Cart.NotFound", "Cart not found."));

            var cart = cartResult.Value;

            if (!cart.Items.Any())
                return Result.Failure(Error.Validation("Cart.Empty", "Cart is empty."));
            var itemCount = cart.Items.Count();
            cart.Checkout();
             
            var saveResult = await this.cartRepository.Save(cart, cancellationToken);
            if (saveResult.IsFailure) return saveResult;

            this.logger.LogInformation(
                "Cart checked out. ActorUserId: {ActorUserId}, CartId: {CartId}, ItemCount: {ItemCount}",
                this.currentUser.UserId,
                cart.Id,
                itemCount);

            return Result.Success();
        }
    }
}
