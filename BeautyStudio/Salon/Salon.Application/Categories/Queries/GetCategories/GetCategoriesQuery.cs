namespace Salon.Application.Categories.Queries.GetCategories
{
    using MediatR;
    using SharedKernel.Results;

    public class GetCategoriesQuery
        : IRequest<Result<CategoriesOutputModel>>
    {
        public GetCategoriesQuery(
            int page,
            string? search = null)
        {
            Page = page;
            Search = search;
        }

        public int Page { get; }
        public string? Search { get; }
    }
}
