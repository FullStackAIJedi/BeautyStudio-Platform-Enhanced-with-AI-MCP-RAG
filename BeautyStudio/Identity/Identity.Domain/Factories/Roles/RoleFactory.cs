namespace Identity.Domain.Factories.Roles
{
    using Identity.Domain.Models;

    public class RoleFactory : IRoleFactory
    {
        private string name = default!;
        private int roleLevel;
        private string? description;

        public IRoleFactory WithName(string name)
        {
            this.name = name;
            return this;
        }

        public IRoleFactory WithRoleLevel(int roleLevel)
        {
            this.roleLevel = roleLevel;
            return this;
        }

        public IRoleFactory WithDescription(string? description)
        {
            this.description = description;
            return this;
        }

        public ApplicationRole Build()
            => new(this.name, this.roleLevel, this.description);
    }
}