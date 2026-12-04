namespace Salon.Infrastructure.Persistence.Repositories
{
    using global::Salon.Application.Admin;
    using global::Salon.Domain.Factories.Roles;
    using global::Salon.Domain.Models.Roles;
    using Microsoft.EntityFrameworkCore;
 
    using SharedKernel.Results;
 
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    internal class RoleRulesRepository : IRoleRulesRepository
    {
        private readonly SalonDbContext db; 
        public RoleRulesRepository(SalonDbContext db) => this.db = db;

        public async Task<Result<(List<int> PermissionCodes, List<int> ResponsibilityCodes)>> GetRules(int roleId, CancellationToken cancellationToken = default)
        {
            var rules = await this.db.RoleRules.Where(r => r.RoleId == roleId).ToListAsync(cancellationToken);
            var permissions = rules.Where(r => r.Type == 1).Select(r => r.Code).ToList();
            var responsibilities = rules.Where(r => r.Type == 2).Select(r => r.Code).ToList();
            return Result<(List<int>, List<int>)>.Success((permissions, responsibilities));
        }

        public async Task<Result> ReplaceRules(int roleId, List<int> permissionCodes, List<int> responsibilityCodes, CancellationToken cancellationToken = default)
        {
            var existing = await this.db.RoleRules.Where(r => r.RoleId == roleId).ToListAsync(cancellationToken);
            this.db.RoleRules.RemoveRange(existing);
              
            var newRules = permissionCodes.Select(code => new RoleRuleFactory()
                .WithRoleId(roleId)
                .WithType(1)
                .WithCode(code)
                .Build())
                .Concat(responsibilityCodes.Select(code => new RoleRuleFactory()
                .WithRoleId(roleId)
                .WithType(2)
                .WithCode(code)
                .Build()))
                .ToList();

            this.db.RoleRules.AddRange(newRules);
            await this.db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result> AddRule(int roleId, int type, int code, CancellationToken cancellationToken = default)
        {
            if (await this.db.RoleRules.AnyAsync(r => r.RoleId == roleId && r.Type == type && r.Code == code, cancellationToken))
                return Result.Success();
             
            this.db.RoleRules.Add(new RoleRuleFactory()
                .WithRoleId(roleId)
                .WithType(type)
                .WithCode(code)
                .Build());
            await this.db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result> RemoveRule(int roleId, int type, int code, CancellationToken cancellationToken = default)
        {
            var rule = await this.db.RoleRules.FirstOrDefaultAsync(r => r.RoleId == roleId && r.Type == type && r.Code == code, cancellationToken);
            if (rule != null)
            {
                this.db.RoleRules.Remove(rule);
                await this.db.SaveChangesAsync(cancellationToken);
            }
            return Result.Success();
        }

        public async Task<Result<bool>> HasRule(int roleId, int type, int code, CancellationToken cancellationToken = default)
            => Result<bool>.Success(await this.db.RoleRules.AnyAsync(r => r.RoleId == roleId && r.Type == type && r.Code == code, cancellationToken));
    }
}