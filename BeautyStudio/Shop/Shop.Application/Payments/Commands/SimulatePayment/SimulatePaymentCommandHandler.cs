namespace Shop.Application.Payments.Commands.SimulatePayment
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;
    using Shop.Application.Carts;
    using Shop.Domain.Factories.Payments;
    using Shop.Domain.Models.Payments;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class SimulatePaymentCommandHandler : IRequestHandler<SimulatePaymentCommand, Result<SimulatePaymentOutputModel>>
    {
        private readonly ICartRepository cartRepository;
        private readonly IPaymentRepository paymentRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<SimulatePaymentCommandHandler> logger;

        public SimulatePaymentCommandHandler(
            ICartRepository cartRepository,
            IPaymentRepository paymentRepository,
            ICurrentUser currentUser,
            ILogger<SimulatePaymentCommandHandler> logger)
        {
            this.cartRepository = cartRepository;
            this.paymentRepository = paymentRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<SimulatePaymentOutputModel>> Handle(SimulatePaymentCommand request, CancellationToken cancellationToken)
        { 
            var existingResult = await this.paymentRepository.FindByIdempotencyKey(request.IdempotencyKey, cancellationToken);
            if (existingResult.IsSuccess)
            {
                var existing = existingResult.Value;

                this.logger.LogDebug(
                    "Idempotent payment request detected. ActorUserId: {ActorUserId}, PaymentId: {PaymentId}, CartId: {CartId}",
                    this.currentUser.UserId,
                    existing.Id,
                    existing.CartId);

                return Result<SimulatePaymentOutputModel>.Success(
                    new SimulatePaymentOutputModel
                    {
                        PaymentId = existing.Id,
                        CartId = existing.CartId,
                        Amount = existing.Amount,
                        Status = "Completed",
                        CompletedAt = existing.CompletedAt
                    });
            }

            var cartResult = await this.cartRepository.FindActiveByUser(this.currentUser.UserId, cancellationToken);
            if (cartResult.IsFailure || !cartResult.Value.Items.Any())
                return Result<SimulatePaymentOutputModel>.Failure(Error.Validation("Payment.EmptyCart", "Cart is empty or not found."));

            var cart = cartResult.Value;

             var payment = new PaymentFactory()
                .WithCartId(cart.Id)
                .WithAmount(cart.Total)
                .WithIdempotencyKey(request.IdempotencyKey)
                .Build();

            payment.SimulateSuccess();
            cart.Checkout();

             var savePaymentResult = await this.paymentRepository.Save(payment, cancellationToken);
            if (savePaymentResult.IsFailure) return Result<SimulatePaymentOutputModel>.Failure(savePaymentResult.Errors.ToArray());

            var saveCartResult = await this.cartRepository.Save(cart, cancellationToken);
            if (saveCartResult.IsFailure) return Result<SimulatePaymentOutputModel>.Failure(saveCartResult.Errors.ToArray());

            this.logger.LogInformation(
                "Payment completed. ActorUserId: {ActorUserId}, PaymentId: {PaymentId}, CartId: {CartId}, Amount: {Amount}",
                this.currentUser.UserId,
                payment.Id,
                payment.CartId,
                payment.Amount);

            return Result<SimulatePaymentOutputModel>.Success(new SimulatePaymentOutputModel
            {
                PaymentId = payment.Id,
                CartId = payment.CartId,
                Amount = payment.Amount,
                Status = "Completed",
                CompletedAt = payment.CompletedAt
            });
        }
    }
}
