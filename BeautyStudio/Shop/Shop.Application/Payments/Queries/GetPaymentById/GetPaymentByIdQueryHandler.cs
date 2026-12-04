namespace Shop.Application.Payments.Queries.GetPaymentById
{
     
    using MediatR;
    using SharedKernel.Results;

    public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, Result<PaymentDetailsOutputModel>>
    {
        private readonly IPaymentRepository paymentRepository; 
        public GetPaymentByIdQueryHandler(IPaymentRepository paymentRepository) 
            => this.paymentRepository = paymentRepository;

        public async Task<Result<PaymentDetailsOutputModel>> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            var paymentResult = await this.paymentRepository.Find(request.Id, cancellationToken);
            if (paymentResult.IsFailure) return Result<PaymentDetailsOutputModel>.Failure(paymentResult.Errors.ToArray());

            var payment = paymentResult.Value;
            return Result<PaymentDetailsOutputModel>.Success(new PaymentDetailsOutputModel
            {
                Id = payment.Id,
                CartId = payment.CartId,
                Amount = payment.Amount,
                Status = payment.Status,
                IdempotencyKey = payment.IdempotencyKey,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt
            });
        }
    }
}
