namespace Salon.Application.Admin
{
    using SharedKernel.Results;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    public interface IRoleRulesRepository
    {
        Task<Result<(List<int> PermissionCodes, List<int> ResponsibilityCodes)>> GetRules(
            int roleId,
            CancellationToken cancellationToken = default);

        Task<Result> ReplaceRules(
            int roleId,
            List<int> permissionCodes,
            List<int> responsibilityCodes,
            CancellationToken cancellationToken = default);

        Task<Result> AddRule(
            int roleId,
            int type,
            int code,
            CancellationToken cancellationToken = default);

        Task<Result> RemoveRule(
            int roleId,
            int type,
            int code,
            CancellationToken cancellationToken = default);

        Task<Result<bool>> HasRule(
            int roleId,
            int type,
            int code,
            CancellationToken cancellationToken = default);
    }
}