namespace Identity.Application.Queries.GetListQuery
{
    using MediatR;

    using Identity.Application.Queries.GetUsersList;
    using SharedKernel.Results;

    public class GetListQuery : 
        IRequest<Result<IEnumerable<ListItemOutputModel>>>
    {
        public string? Search { get; set; }
        public int? UserRoleId { get; set; } 
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
