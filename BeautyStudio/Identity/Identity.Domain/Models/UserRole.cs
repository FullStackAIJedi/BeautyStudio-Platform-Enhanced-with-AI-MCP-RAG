namespace Identity.Domain.Models
{
    public class UserRole
    {
        internal UserRole(int roleId)
        {
            if (roleId < 0)
                throw new ArgumentException(
                    "RoleId must be greater than zero.",
                    nameof(roleId));

            RoleId = roleId;
        }

        internal UserRole(int userId, int roleId)
        {
            if (userId <= 0)
                throw new ArgumentException(
                    "UserId must be greater than zero.",
                    nameof(userId));

            if (roleId < 0)
                throw new ArgumentException(
                    "RoleId must be greater than zero.",
                    nameof(roleId));

            UserId = userId;
            RoleId = roleId;
        }

        private UserRole() { }

        public int UserId { get; private set; }
        public ApplicationUser User { get; private set; } = default!;

        public int RoleId { get; private set; }
        public ApplicationRole Role { get; private set; } = default!;
    }
}
