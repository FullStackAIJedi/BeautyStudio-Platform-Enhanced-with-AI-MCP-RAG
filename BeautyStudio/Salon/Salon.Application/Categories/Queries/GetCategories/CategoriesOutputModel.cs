namespace Salon.Application.Categories.Queries.GetCategories
{
    public class CategoriesOutputModel
    {
        public CategoriesOutputModel(
            IEnumerable<CategoryOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<CategoryOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }

    public class CategoryOutputModel
    {
        public int Id { get; set; }    
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
 
    }
}
