namespace Shop.Application.Payments.Queries.GetMyPayments
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetMyPaymentsQuery : IRequest<Result<GetMyPaymentsOutputModel>>
    {
        public int Page { get; set; } = 1;
    }
}
