namespace Identity.Infrastructure.Persistence.Repositories
{
    using Microsoft.EntityFrameworkCore;

    using Identity.Application.Queries.GetUsersList;
    using Identity.Application.Users;
    using Identity.Domain.Models;

    internal class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext db; 
        public UserRepository(IdentityDbContext db) 
            => this.db = db;

        public async Task<ApplicationUser?> Find(
            int id, 
            CancellationToken cancellationToken = default)
            => await this.db.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        public async Task<ApplicationUser?> FindEmployees(
            int id, 
            CancellationToken cancellationToken = default)
            => await this.db.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(
                    u => u.Id == id && u.UserRoles.Any(ur => ur.RoleId > 0),
                    cancellationToken);

        public async Task<ApplicationUser?> FindByEmail(
            string email, 
            CancellationToken cancellationToken = default)
            => await this.db.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        public async Task<bool> Exists(
            string email, 
            CancellationToken cancellationToken = default)
            => await this.db.Users.AnyAsync(u => u.Email == email, cancellationToken);

        public async Task Save(
            ApplicationUser user, 
            CancellationToken cancellationToken = default)
        {
            this.db.Users.Update(user);
            await this.db.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<ListItemOutputModel>> GetListings(
            string? search,
            int skip,
            int take,
            int userRoleId = 1,
            CancellationToken cancellationToken = default)
        {
            var query = this.db.Users
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(u =>
                    u.Email.Contains(term) ||
                    u.UserName.Contains(term) ||
                    u.FirstName.Contains(term) ||
                    u.LastName.Contains(term));
            }

            if (userRoleId == 1)
            {
                query = query.Where(u => u.UserRoles.Any(ur => ur.RoleId == 1));
            }
            else
            {
                query = query.Where(u => u.UserRoles.Any(ur => ur.RoleId != 1));
            }

            return await query
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .OrderBy(u => u.Id)
                .Skip(skip)
                .Take(take)
                .Select(u => new ListItemOutputModel(u))
                .ToListAsync(cancellationToken);
        }

        public async Task<int> Total(
            string? search,
            int? roleLevel,
            CancellationToken cancellationToken = default)
        {
            var query = this.db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    u.Email.ToLower().Contains(term) ||
                    u.UserName.ToLower().Contains(term) ||
                    u.FirstName.ToLower().Contains(term) ||
                    u.LastName.ToLower().Contains(term));
            }

            if (roleLevel.HasValue)
            {
                query = query.Where(u =>
                    u.UserRoles.Any(ur => ur.Role.RoleLevel == roleLevel.Value));
            }

            return await query.CountAsync(cancellationToken);
        } 
    }
}
