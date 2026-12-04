namespace Identity.Application.Queries.GetUsersList
{
    using MediatR;

    using Identity.Application.Users;
    using SharedKernel.Results;

    public class GetUsersListQueryHandler 
        : IRequestHandler<GetUsersListQuery, Result<GetUsersListOutputModel>>
    {
        private const int UsersPerPage = 20; 
        private readonly IUserRepository userRepository;

        public GetUsersListQueryHandler(IUserRepository userRepository) 
            => this.userRepository = userRepository;

        public async Task<Result<GetUsersListOutputModel>> Handle(
            GetUsersListQuery request, 
            CancellationToken cancellationToken)
        {
            var skip = (request.Page - 1) * UsersPerPage;

            var users = await this.userRepository.GetListings(
                request.Search, 
                request.RoleLevel, 
                skip, UsersPerPage, 
                cancellationToken);

            var total = await userRepository.Total(
                request.Search, 
                request.RoleLevel, 
                cancellationToken);

            var totalPages = (int)Math.Ceiling((double)total / UsersPerPage);

            return Result<GetUsersListOutputModel>
                .Success(new GetUsersListOutputModel(users, request.Page, totalPages));
        }
    }
}
