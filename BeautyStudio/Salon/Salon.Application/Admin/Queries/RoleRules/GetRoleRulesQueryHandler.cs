namespace Salon.Application.Admin.Queries.RoleRules
{ 
    using MediatR;
    using SharedKernel.Results;
    using Salon.Application.Admin;

    public class GetRoleRulesQueryHandler : IRequestHandler<GetRoleRulesQuery, Result<GetRoleRulesOutputModel>>
    {
        private readonly IRoleRulesRepository roleRulesRepository;

        public GetRoleRulesQueryHandler(IRoleRulesRepository roleRulesRepository) => this.roleRulesRepository = roleRulesRepository;

        public async Task<Result<GetRoleRulesOutputModel>> Handle(GetRoleRulesQuery request, CancellationToken cancellationToken)
        {
            var rulesResult = await this.roleRulesRepository.GetRules(request.RoleId, cancellationToken);
            if (rulesResult.IsFailure) return Result<GetRoleRulesOutputModel>.Failure(rulesResult.Errors.ToArray());

            var (permissions, responsibilities) = rulesResult.Value;
            return Result<GetRoleRulesOutputModel>.Success(new GetRoleRulesOutputModel(request.RoleId, permissions, responsibilities));
        }
    }
}
