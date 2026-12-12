namespace Identity.Infrastructure.Persistence.Repositories
{
    using Microsoft.EntityFrameworkCore;

    using Identity.Domain.Models;
    using Identity.Application.Users;
    using Identity.Application.Queries.GetRolesList;
    using Identity.Application.Queries.GetUsersList;
 
    internal class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext db; 
        public UserRepository(IdentityDbContext db) 
            => this.db = db;

        public async Task<List<RoleOutputModel>> GetListings(
            int skip,
            int take,
            CancellationToken cancellationToken = default)
        {
            return await db.Roles
                .AsNoTracking()
                .OrderBy(r => r.RoleLevel)
                .ThenBy(r => r.Id)
                .Skip(skip)
                .Take(take)
                .Select(r => new RoleOutputModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    RoleLevel = r.RoleLevel,
                    Description = r.Description
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<ApplicationUser?> Find(
            int id, 
            CancellationToken cancellationToken = default)
                => await this.db.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        public async Task<ApplicationRole?> FindRole(
            int id,
            CancellationToken cancellationToken = default)
                =>  await db.Roles
                    .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
          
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
            Console.WriteLine(
                $"[USER REPOSITORY] BEFORE SAVE | EntityState={this.db.Entry(user).State}");

            db.Users.Update(user);
            await db.SaveChangesAsync(cancellationToken);

            Console.WriteLine(
                $"[USER REPOSITORY] AFTER SAVE | EntityState={this.db.Entry(user).State}");
        } 
          
        public async Task<List<ListItemOutputModel>> GetListings(
            string? search,
            int skip,
            int take,
            int userRoleId,
            CancellationToken cancellationToken = default)
        {
            var query = db.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(u =>
                    u.Email.Contains(term) ||
                    u.UserName.Contains(term) ||
                    u.FirstName.Contains(term) ||
                    u.LastName.Contains(term));
            }

            query = userRoleId == 1
                ? query.Where(u => u.UserRoles.Any(ur => ur.RoleId == 1))
                : query.Where(u => u.UserRoles.Any(ur => ur.RoleId != 1));

            return await query
                .OrderBy(u => u.Id)
                .Skip(skip)
                .Take(take)
                .Select(u => new ListItemOutputModel
                {
                    Id = u.Id,
                    Email = u.Email,
                    UserName = u.UserName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Avatar = u.Avatar,
                    PhoneNumber = u.PhoneNumber,
                    EmailVerified = u.EmailVerified,
                    PhoneVerified = u.PhoneVerified,
                    LastLoginAt = u.LastLoginAt,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive,
                    IsBlocked = u.IsBlocked,

                    RoleName = u.UserRoles
                        .Select(ur => ur.Role.Name)
                        .FirstOrDefault(),

                    RoleLevel = u.UserRoles
                        .Select(ur => (int?)ur.Role.RoleLevel)
                        .FirstOrDefault() ?? 0
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> Add(
            ApplicationRole role,
            CancellationToken cancellationToken = default)
        {
            await db.Roles.AddAsync(role, cancellationToken); 
            return true;
        }

        public Task<bool> Delete(
            ApplicationRole role,
            CancellationToken cancellationToken = default)
        {
            db.Roles.Remove(role); 
            return Task.FromResult(true);
        }

        public async Task<bool> Save(
            CancellationToken cancellationToken = default)
        {
            var result = await db.SaveChangesAsync(cancellationToken); 
            return result > 0;
        }

        public async Task<bool> HasUsersWithRole(
            int roleId,
            CancellationToken cancellationToken = default)
        {
            return await db.UserRoles
                .AnyAsync(ur => ur.RoleId == roleId, cancellationToken);
        }

        public async Task<IReadOnlyList<RoleOutputModel>> GetRoleListings(
            string? search,
            int skip,
            int take,
            CancellationToken cancellationToken = default)
        {
            var query = db.Roles.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(r => r.Name.ToLower().Contains(term));
            }

            return await query
                .OrderBy(r => r.RoleLevel)
                .Skip(skip)
                .Take(take)
                .Select(r => new RoleOutputModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    RoleLevel = r.RoleLevel,
                    Description = r.Description
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetNextNumber()
            =>  await db.Roles.MaxAsync(r => (int?) r.RoleLevel) ?? 0;
    }
}
