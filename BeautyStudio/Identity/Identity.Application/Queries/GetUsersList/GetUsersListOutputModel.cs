namespace Identity.Application.Queries.GetUsersList
{
    public class GetUsersListOutputModel
    {
        public GetUsersListOutputModel(
            IEnumerable<ListItemOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<ListItemOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }
}
