namespace SharedKernel.Results
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; } = [];
        public int Page { get; set; }
        public int PageSize { get; set; }
        public bool HasNextPage { get; set; }

        public static PagedResult<T> Create(
            IEnumerable<T> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            return new PagedResult<T>
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                HasNextPage = hasNextPage
            };
        }
    }
}
