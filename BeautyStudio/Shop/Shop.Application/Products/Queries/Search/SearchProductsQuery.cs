namespace Shop.Application.Products.Queries.Search
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SearchProductsQuery : IRequest<Result<SearchProductsOutputModel>>
    {
        public string? Search { get; set; }
        public bool? OnlyActive { get; set; }
        public int Page { get; set; } = 1;
    }
}
