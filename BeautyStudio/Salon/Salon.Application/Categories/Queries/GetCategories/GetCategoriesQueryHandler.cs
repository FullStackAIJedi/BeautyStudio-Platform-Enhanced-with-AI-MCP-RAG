namespace Salon.Application.Categories.Queries.GetCategories
{
    using MediatR;  
    using SharedKernel.Results;

    public class GetCategoriesQueryHandler
     : IRequestHandler<GetCategoriesQuery, Result<CategoriesOutputModel>>
    {
        private const int PageSize = 10;
        private readonly ICategoryRepository categoryRepository;

        public GetCategoriesQueryHandler(
            ICategoryRepository categoryRepository)
                => this.categoryRepository = categoryRepository;

        public async Task<Result<CategoriesOutputModel>> Handle(
            GetCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);

            var output = await categoryRepository.GetCategories(
                page,
                PageSize,
                request.Search,
                cancellationToken);

            return Result<CategoriesOutputModel>.Success(output);
        }
    }
}
