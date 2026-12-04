namespace Shop.Application.Products.Queries.GetMyCart
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetMyCartQuery : IRequest<Result<GetMyCartOutputModel>>
    {
    }
}
