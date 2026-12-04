namespace Shop.Application.Payments.Queries.GetPaymentById
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetPaymentByIdQuery : IRequest<Result<PaymentDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
