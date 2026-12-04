namespace Shop.Api.Controllers
{
     
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Shop.Application.Products.Commands.Create;
    using Shop.Application.Products.Commands.Delete;
    using Shop.Application.Products.Commands.Edit;
    using Shop.Application.Products.Queries.Details;
    using Shop.Application.Products.Queries.Search;

    [ApiController]
    [Route("api/shop/products")]
    public class ProductsController : BaseApiController
    {
        private readonly IMediator mediator; 
        public ProductsController(IMediator mediator) => this.mediator = mediator;

        [HttpGet("public")]
        [AllowAnonymous]
        public async Task<IActionResult> PublicSearch([FromQuery] SearchProductsQuery query)
            => HandleResult(await this.mediator.Send(query));

        [HttpGet]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> Search([FromQuery] SearchProductsQuery query)
            => HandleResult(await this.mediator.Send(query));

        [HttpGet("{id:int}")]
        [Authorize(Policy = "Authenticated")]
        public async Task<IActionResult> Details(int id)
            => HandleResult(await this.mediator.Send(new ProductDetailsQuery { Id = id }));

        [HttpPost]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
            => HandleResult(await this.mediator.Send(command));

        [HttpPut("{id:int}")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Edit(int id, [FromBody] EditProductCommand command)
        {
            command.Id = id;
            return HandleResult(await this.mediator.Send(command));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "Management")]
        public async Task<IActionResult> Delete(int id)
            => HandleResult(await this.mediator.Send(new DeleteProductCommand { Id = id }));
    }
}
