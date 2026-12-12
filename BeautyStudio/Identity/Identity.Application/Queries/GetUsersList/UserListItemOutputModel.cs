namespace Identity.Application.Queries.GetUsersList
{   
    public class ListItemOutputModel
    {
        public int Id { get; init; }
        public string Email { get; init; } = null!;
        public string UserName { get; init; } = null!;
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string Avatar { get; init; } = null!;
        public string PhoneNumber { get; init; } = null!;

        public bool IsActive { get; init; }
        public bool IsBlocked { get; init; }
        public bool EmailVerified { get; init; }
        public bool PhoneVerified { get; init; }

        public DateTime CreatedAt { get; init; }
        public DateTime? LastLoginAt { get; init; }

        public string? RoleName { get; init; }
        public int RoleLevel { get; init; }
    }
}
