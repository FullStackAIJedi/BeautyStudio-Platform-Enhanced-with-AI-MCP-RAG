namespace Shop.Api.Controllers
{
     
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Shop.Application.Carts.Commands.AddProduct;
    using Shop.Application.Carts.Commands.Checkout;
    using Shop.Application.Products.Queries.GetMyCart;

    [ApiController]
    [Route("api/shop/cart")]
    public class CartsController : BaseApiController
    {
        private readonly IMediator mediator;

        public CartsController(IMediator mediator) => this.mediator = mediator;

        [HttpGet]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> GetMyCart()
            => HandleResult(await this.mediator.Send(new GetMyCartQuery()));

        [HttpPost("items")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> AddProduct([FromBody] AddProductToCartCommand command)
            => HandleResult(await this.mediator.Send(command));

        [HttpPost("checkout")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> Checkout()
            => HandleResult(await this.mediator.Send(new CheckoutCartCommand()));
    }
}
