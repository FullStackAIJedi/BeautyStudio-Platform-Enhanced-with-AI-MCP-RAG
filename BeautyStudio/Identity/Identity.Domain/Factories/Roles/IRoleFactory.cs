namespace Identity.Domain.Factories.Roles
{
    using Identity.Domain.Models;

    public interface IRoleFactory
    {
        IRoleFactory WithName(string name);
        IRoleFactory WithRoleLevel(int roleLevel);
        IRoleFactory WithDescription(string? description);

        ApplicationRole Build();
    }
}