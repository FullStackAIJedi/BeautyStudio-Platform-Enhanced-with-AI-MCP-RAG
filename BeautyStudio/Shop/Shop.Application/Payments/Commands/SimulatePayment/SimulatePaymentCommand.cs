namespace Shop.Application.Payments.Commands.SimulatePayment
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SimulatePaymentCommand : IRequest<Result<SimulatePaymentOutputModel>>
    {
        public string IdempotencyKey { get; set; } = default!;
    }
}
