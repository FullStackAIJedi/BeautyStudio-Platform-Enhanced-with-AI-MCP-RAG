namespace Shop.Application.Carts.Commands.AddSalonService
{
    
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AddSalonServiceToCartCommandHandler : IRequestHandler<AddSalonServiceToCartCommand, Result>
    {
        private readonly ICartRepository cartRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AddSalonServiceToCartCommandHandler> logger;

        public AddSalonServiceToCartCommandHandler(
            ICartRepository cartRepository,
            ICurrentUser currentUser,
            ILogger<AddSalonServiceToCartCommandHandler> logger)
        {
            this.cartRepository = cartRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(AddSalonServiceToCartCommand request, CancellationToken cancellationToken)
        {
            var userId = this.currentUser.UserId;
            var cartResult = await this.cartRepository.FindActiveByUser(request.UserId, cancellationToken);
            if (cartResult.IsFailure)
            {
                var createResult = await this.cartRepository.CreateForUser(request.UserId, cancellationToken);
                if (createResult.IsFailure) return createResult;
                cartResult = createResult;
            }

            var cart = cartResult.Value;
            cart.AddSalonService(request.AppointmentId, request.ServiceName, request.Price);

            var saveResult = await this.cartRepository.Save(cart, cancellationToken);
            if (saveResult.IsFailure) return saveResult;

            this.logger.LogInformation(
                "Salon service added to cart. ActorUserId: {ActorUserId}, AppointmentId: {AppointmentId}, CartId: {CartId}",
                userId,
                request.AppointmentId,
                cart.Id);

            return Result.Success();
        }
    }
}
