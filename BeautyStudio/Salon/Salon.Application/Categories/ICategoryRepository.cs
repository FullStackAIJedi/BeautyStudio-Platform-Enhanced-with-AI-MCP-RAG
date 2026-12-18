namespace Salon.Application.Categories
{ 
    using Salon.Domain.Models.Categories;
    using Salon.Application.Categories.Queries.GetCategories;

    using SharedKernel.Models;
    using SharedKernel.Results;

    public interface ICategoryRepository
    {
        Task<CategoriesOutputModel>
            GetCategories(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<Result<Category>> Find(
            int id, 
            CancellationToken cancellationToken = default);

        Task Save(
            Category category, 
            CancellationToken cancellationToken = default);

        Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
            Specification<Category> specification, 
            int skip = 0, 
            int take = int.MaxValue, 
            CancellationToken cancellationToken = default);

        Task<Result<int>> Total(
            Specification<Category> specification, 
            CancellationToken cancellationToken = default);
    }
}
