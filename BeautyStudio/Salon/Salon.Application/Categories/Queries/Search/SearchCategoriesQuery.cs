namespace Salon.Application.Categories.Queries.Search
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SearchCategoriesQuery : IRequest<Result<SearchCategoriesOutputModel>>
    {
        public string? Search { get; set; }
        public bool? OnlyActive { get; set; }
        public int Page { get; set; } = 1;
    }
}
