namespace Shop.Api.Controllers
{
     
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Shop.Application.Payments.Commands.SimulatePayment;
    using Shop.Application.Payments.Queries.GetMyPayments;
    using Shop.Application.Payments.Queries.GetPaymentById;

    [ApiController]
    [Route("api/shop/payments")]
    public class PaymentsController : BaseApiController
    {
        private readonly IMediator mediator;

        public PaymentsController(IMediator mediator) => this.mediator = mediator;

        [HttpPost("simulate")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> SimulatePayment([FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                return BadRequest(new[] { "Missing 'Idempotency-Key' header." });

            return HandleResult(await this.mediator.Send(new SimulatePaymentCommand { IdempotencyKey = idempotencyKey }));
        }

        [HttpGet("my")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> MyPayments([FromQuery] GetMyPaymentsQuery query)
            => HandleResult(await this.mediator.Send(query));

        [HttpGet("{id:int}")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> Details(int id)
            => HandleResult(await this.mediator.Send(new GetPaymentByIdQuery { Id = id }));
    }
}
