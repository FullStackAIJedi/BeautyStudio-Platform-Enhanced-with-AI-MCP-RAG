namespace Salon.Domain.Factories.Roles
{
    using Salon.Domain.Models.Roles;

    public interface IRoleRuleFactory
    {
        IRoleRuleFactory WithRoleId(int roleId);
        IRoleRuleFactory WithType(int type);
        IRoleRuleFactory WithCode(int code);

        RoleRule Build();
    }
}