namespace Salon.Application.Admin.Queries.RoleRules
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetRoleRulesQuery : IRequest<Result<GetRoleRulesOutputModel>>
    {
        public int RoleId { get; set; }
    }
}
