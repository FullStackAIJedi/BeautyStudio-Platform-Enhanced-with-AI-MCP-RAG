namespace Salon.Infrastructure.Persistence.Repositories
{ 
    namespace Salon.Infrastructure.Persistence.Repositories
    {
        using AutoMapper;
        using global::Salon.Application.Categories;
        using global::Salon.Domain.Models.Categories;
        using global::Salon.Infrastructure.Persistence.Common;
        using Microsoft.EntityFrameworkCore;
     
        using SharedKernel.Models;
        using SharedKernel.Results;
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Threading;
        using System.Threading.Tasks;

        internal class CategoryRepository : 
            DataRepository<SalonDbContext, Category>, ICategoryRepository
        {
            private readonly IMapper mapper; 

            public CategoryRepository(
                SalonDbContext db, 
                IMapper mapper) : base(db)
                => this.mapper = mapper; 
            

            public async Task<Result<Category>> Find(
                int id, 
                CancellationToken cancellationToken = default)
            {
                try
                {
                    var category = await All()
                        .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

                    return category is null
                        ? Result<Category>.Failure(
                            Error.NotFound("Category.NotFound", "Category not found."))
                        : Result<Category>.Success(category);
                }
                catch (Exception ex)
                {
                     return Result<Category>.Failure(
                         Error.Failure("Category.RetrievalFailed", 
                            "An error occurred while retrieving the category."));
                }
            }

            public async Task Save(
                Category category, 
                CancellationToken cancellationToken = default)
            {
                if (category.Id == 0) 
                    Data.Categories.Add(category);

                else 
                    Data.Categories.Update(category);

                await Data.SaveChangesAsync(cancellationToken);
            }

            public async Task<Result> Delete(
                int id, 
                CancellationToken cancellationToken = default)
            {
                try
                {
                    var category = await Data.Categories
                        .FindAsync(new object[] { id }, cancellationToken);

                    if (category == null)
                        return Result.Failure(
                            Error.NotFound("Category.NotFound", "Category not found."));

                    this.Data.Categories.Remove(category);
                    await this.Data.SaveChangesAsync(cancellationToken);

                    return Result.Success();
                }
                catch (Exception ex)
                {
                     return Result.Failure(
                         Error.Failure("Category.DeletionFailed", 
                         "An error occurred while deleting the category."));
                }
            }

            public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
                Specification<Category> specification,
                int skip = 0,
                int take = int.MaxValue,
                CancellationToken cancellationToken = default)
            {
                try
                {
                    var listings = await this.mapper
                        .ProjectTo<TOutputModel>(this.All().Where(specification))
                        .Skip(skip)
                        .Take(take)
                        .ToListAsync(cancellationToken);

                    return Result<IEnumerable<TOutputModel>>.Success(listings);
                }
                catch (Exception ex)
                {
                     return Result<IEnumerable<TOutputModel>>.Failure(
                         Error.Failure("Category.ListingsFailed", 
                         "An error occurred while retrieving listings."));
                }
            }

            public async Task<Result<int>> Total(
                Specification<Category> specification, 
                CancellationToken cancellationToken = default)
            {
                try
                {
                    var total = await this.All().Where(specification)
                        .CountAsync(cancellationToken);

                    return Result<int>.Success(total);
                }
                catch (Exception ex)
                {
                     return Result<int>.Failure(
                         Error.Failure("Category.CountFailed", 
                         "An error occurred while counting categories."));
                }
            }
        }
    }
}
