namespace Salon.Domain.Factories.Roles
{
    using Salon.Domain.Models.Roles;

    public class RoleRuleFactory : IRoleRuleFactory
    {
        private int roleId;
        private int type;
        private int code;

        public IRoleRuleFactory WithRoleId(int roleId)
        {
            this.roleId = roleId;
            return this;
        }

        public IRoleRuleFactory WithType(int type)
        {
            this.type = type;
            return this;
        }

        public IRoleRuleFactory WithCode(int code)
        {
            this.code = code;
            return this;
        }

        public RoleRule Build()
        {
            return new RoleRule(
                this.roleId,
                this.type,
                this.code);
        }
    }
}