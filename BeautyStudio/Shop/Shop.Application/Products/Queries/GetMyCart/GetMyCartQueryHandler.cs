namespace Shop.Application.Products.Queries.GetMyCart
{
     
    using MediatR;
    using SharedKernel.Results;
    using SharedKernel.Security;
    using Shop.Application.Carts;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class GetMyCartQueryHandler : IRequestHandler<GetMyCartQuery, Result<GetMyCartOutputModel>>
    {
        private readonly ICartRepository cartRepository;
        private readonly ICurrentUser currentUser;

        public GetMyCartQueryHandler(ICartRepository cartRepository, ICurrentUser currentUser)
        {
            this.cartRepository = cartRepository;
            this.currentUser = currentUser;
        }

        public async Task<Result<GetMyCartOutputModel>> Handle(GetMyCartQuery request, CancellationToken cancellationToken)
        {
            var cartResult = await this.cartRepository.FindActiveByUser(this.currentUser.UserId, cancellationToken);

            if (cartResult.IsFailure)
            {
                return Result<GetMyCartOutputModel>.Success(new GetMyCartOutputModel(0, new List<CartItemOutputModel>(), 0));
            }

            var cart = cartResult.Value;

            return Result<GetMyCartOutputModel>.Success(new GetMyCartOutputModel(
                cart.Id,
                cart.Items.Select(i => new CartItemOutputModel
                {
                    Id = i.Id,
                    ReferenceId = i.ReferenceId,
                    Name = i.Name,
                    Price = i.Price,
                    Quantity = i.Quantity,
                    Type = i.Type
                }).ToList(),
                cart.Total));
        }
    }
}
