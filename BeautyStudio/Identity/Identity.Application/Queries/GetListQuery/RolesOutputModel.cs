namespace Identity.Application.Queries.GetRolesList
{ 

    public class RolesOutputModel
    {
        public RolesOutputModel(
            IEnumerable<RoleOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<RoleOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }
}