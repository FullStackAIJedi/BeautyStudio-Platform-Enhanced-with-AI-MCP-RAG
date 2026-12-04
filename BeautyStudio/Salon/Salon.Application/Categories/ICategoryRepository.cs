namespace Salon.Application.Categories
{ 
    using SharedKernel.Results;
    using SharedKernel.Models;
    using Salon.Domain.Models.Categories;

    public interface ICategoryRepository
    {
        Task<Result<Category>> Find(int id, CancellationToken cancellationToken = default);
        Task Save(Category category, CancellationToken cancellationToken = default);
        Task<Result> Delete(int id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Category> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default);
        Task<Result<int>> Total(Specification<Category> specification, CancellationToken cancellationToken = default);
    }
}
