namespace Identity.Domain.Factories.UserRoles
{
    using Identity.Domain.Models;
    public interface IUserRoleFactory
    {
        IUserRoleFactory WithUserId(int userId);
        IUserRoleFactory WithRoleId(int roleId);

        UserRole Build();
    }
}