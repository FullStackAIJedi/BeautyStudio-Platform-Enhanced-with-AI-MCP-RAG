namespace Identity.Application.Users
{
    using Identity.Domain.Models; 
    using Identity.Application.Queries.GetRolesList;
    using Identity.Application.Queries.GetUsersList;
 
    public interface IUserRepository
    {
        Task<int> GetNextNumber();

        Task<ApplicationUser?> Find(
            int id, 
            CancellationToken cancellationToken = default);

        Task<ApplicationRole?> FindRole(
            int id,
            CancellationToken cancellationToken = default);

        Task<ApplicationUser?> FindEmployees(
            int id, 
            CancellationToken cancellationToken = default);

        Task<ApplicationUser?> FindByEmail(
            string email, 
            CancellationToken cancellationToken = default);

        Task<bool> Exists(
            string email, 
            CancellationToken cancellationToken = default);

        Task Save(
            ApplicationUser user, 
            CancellationToken cancellationToken = default);

        Task<bool> Add(
            ApplicationRole role,
            CancellationToken cancellationToken = default);

        Task<bool> Delete(
            ApplicationRole role,
            CancellationToken cancellationToken = default);

        Task<bool> Save(
            CancellationToken cancellationToken = default);

        Task<bool> HasUsersWithRole(
            int roleId,
            CancellationToken cancellationToken = default);

        Task<List<ListItemOutputModel>> GetListings(
            string? search,
            int skip,
            int take,
            int userRoleId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<RoleOutputModel>> GetRoleListings(
        string? search,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
    }
}
