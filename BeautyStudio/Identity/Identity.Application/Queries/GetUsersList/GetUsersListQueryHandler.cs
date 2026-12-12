namespace Identity.Application.Queries.GetUsersList
{
    using MediatR;

    using Identity.Application.Users;
    using SharedKernel.Results;

    public class GetUsersListQueryHandler
        : IRequestHandler<GetUsersListQuery, Result<GetUsersListOutputModel>>
    {
        private const int UsersPerPage = 10;
        private readonly IUserRepository userRepository;

        public GetUsersListQueryHandler(IUserRepository userRepository)
            => this.userRepository = userRepository;

        public async Task<Result<GetUsersListOutputModel>> Handle(
            GetUsersListQuery request,
            CancellationToken cancellationToken)
        {
            var skip = (request.Page - 1) * UsersPerPage;

            var users = await userRepository.GetListings(
                request.Search,
                skip,
                UsersPerPage + 1,
                request.RoleLevel,
                cancellationToken);

            var hasNextPage = users.Count > UsersPerPage;

            var items = users
                .Take(UsersPerPage)
                .ToList();

            return Result<GetUsersListOutputModel>.Success(
                new GetUsersListOutputModel(
                    items,
                    request.Page,
                    UsersPerPage,
                    hasNextPage));
        }
    } 
}
