namespace Identity.Application.Queries.GetRolesList;

using MediatR;
using Identity.Application.Users;
using SharedKernel.Results;

public class GetRolesListQueryHandler
    : IRequestHandler<GetRolesListQuery, Result<RolesOutputModel>>
{
    private const int RolesPerPage = 10;
    private readonly IUserRepository userRepository;

    public GetRolesListQueryHandler(IUserRepository userRepository)
        => this.userRepository = userRepository;

    public async Task<Result<RolesOutputModel>> Handle(
        GetRolesListQuery request,
        CancellationToken cancellationToken)
    {
        var skip = (request.Page - 1) * RolesPerPage;

        // Подаваме search към repository-то
        var roles = await userRepository.GetRoleListings(
            request.Search,
            skip,
            RolesPerPage + 1,
            cancellationToken);

        var hasNextPage = roles.Count > RolesPerPage;

        var data = roles
            .Take(RolesPerPage)
            .ToList();

        return Result<RolesOutputModel>.Success(
            new RolesOutputModel(
                data,
                request.Page,
                RolesPerPage,
                hasNextPage));
    }
}