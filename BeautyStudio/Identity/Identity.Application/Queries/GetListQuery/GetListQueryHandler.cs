namespace Identity.Application.Queries.GetListQuery
{
    using MediatR;

    using Identity.Application.Queries.GetUsersList;
    using Identity.Application.Users;
 
    using SharedKernel.Results;

    public class GetListQueryHandler
        : IRequestHandler<GetListQuery, Result<IEnumerable<ListItemOutputModel>>>
    {
        private readonly IUserRepository userRepository;

        public GetListQueryHandler(IUserRepository userRepository)
            => this.userRepository = userRepository;

        public async Task<Result<IEnumerable<ListItemOutputModel>>> Handle(
            GetListQuery request,
            CancellationToken cancellationToken)
        {
            var skip = (request.Page - 1) * request.PageSize;

            var users = await userRepository.GetListings(
                request.Search,
                skip,
                request.PageSize,
                request.UserRoleId ?? 1,
                cancellationToken); 

            return Result<IEnumerable<ListItemOutputModel>>.Success(users);
        }
    } 
}
