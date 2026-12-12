namespace Identity.Application.Queries.GetUsersList
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetUsersListQuery 
        : IRequest<Result<GetUsersListOutputModel>>
    {
        public string? Search { get; set; }
        public int RoleLevel { get; set; }
        public int Page { get; set; } = 1;
    }
}
