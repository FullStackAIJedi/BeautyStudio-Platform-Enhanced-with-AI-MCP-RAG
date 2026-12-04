namespace Identity.Domain.Factories.UserRoles
{
    using Identity.Domain.Models;

    public class UserRoleFactory : IUserRoleFactory
    {
        private int userId;
        private int roleId;

        public IUserRoleFactory WithUserId(int userId)
        {
            this.userId = userId;
            return this;
        }

        public IUserRoleFactory WithRoleId(int roleId)
        {
            this.roleId = roleId;
            return this;
        }

        public UserRole Build()
        {
            return new UserRole(
                this.userId,
                this.roleId);
        }
    }
}
