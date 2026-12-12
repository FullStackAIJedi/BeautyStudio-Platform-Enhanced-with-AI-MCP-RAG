namespace Identity.Application.Queries.GetRolesList;

using MediatR;
using SharedKernel.Results;

public class GetRolesListQuery : IRequest<Result<RolesOutputModel>>
{
    public GetRolesListQuery(int page, string? search = null)
    {
        Page = page;
        Search = search;
    }

    public int Page { get; }
    public string? Search { get; }
}