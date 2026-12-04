namespace Shop.Application.Payments.Queries.GetMyPayments
{
     
    using MediatR;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class GetMyPaymentsQueryHandler : IRequestHandler<GetMyPaymentsQuery, Result<GetMyPaymentsOutputModel>>
    {
        private const int PaymentsPerPage = 20;
        private readonly IPaymentRepository paymentRepository;
        private readonly ICurrentUser currentUser;

        public GetMyPaymentsQueryHandler(IPaymentRepository paymentRepository, ICurrentUser currentUser)
        {
            this.paymentRepository = paymentRepository;
            this.currentUser = currentUser;
        }

        public async Task<Result<GetMyPaymentsOutputModel>> Handle(GetMyPaymentsQuery request, CancellationToken cancellationToken)
        {
            var skip = (request.Page - 1) * PaymentsPerPage;

            var paymentsResult = await this.paymentRepository.GetByUser(this.currentUser.UserId, skip, PaymentsPerPage, cancellationToken);
            var totalResult = await this.paymentRepository.TotalByUser(this.currentUser.UserId, cancellationToken);

            if (paymentsResult.IsFailure) return Result<GetMyPaymentsOutputModel>.Failure(paymentsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<GetMyPaymentsOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / PaymentsPerPage);

            var output = new GetMyPaymentsOutputModel(
                paymentsResult.Value.Select(p => new PaymentListItemOutputModel
                {
                    Id = p.Id,
                    CartId = p.CartId,
                    Amount = p.Amount,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt,
                    CompletedAt = p.CompletedAt
                }).ToList(),
                request.Page,
                totalPages);

            return Result<GetMyPaymentsOutputModel>.Success(output);
        }
    }
}
