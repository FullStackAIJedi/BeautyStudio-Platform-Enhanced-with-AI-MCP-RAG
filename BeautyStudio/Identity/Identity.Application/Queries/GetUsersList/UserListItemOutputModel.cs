namespace Identity.Application.Queries.GetUsersList
{  
    using Identity.Domain.Models;

    public class ListItemOutputModel
    {
        public ListItemOutputModel(ApplicationUser user)
        {
            Id = user.Id;
            Email = user.Email;
            UserName = user.UserName;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Avatar = user.Avatar;
            PhoneNumber = user.PhoneNumber;
            EmailVerified = user.EmailVerified;
            PhoneVerified = user.PhoneVerified;
            LastLoginAt = user.LastLoginAt;
            CreatedAt = user.CreatedAt;
            IsActive = user.IsActive;
            IsBlocked = user.IsBlocked;

            RoleName = user.UserRoles.FirstOrDefault()?.Role.Name;
            RoleLevel = user.UserRoles.FirstOrDefault()?.Role.RoleLevel ?? 0;
        }

        public int Id { get; }
        public string Email { get; }
        public string UserName { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Avatar { get; }
        public string PhoneNumber { get; }
        public bool IsActive { get; }
        public bool IsBlocked { get; }
        public bool EmailVerified { get; }
        public bool PhoneVerified { get; }
        public DateTime CreatedAt { get; }
        public DateTime? LastLoginAt { get; }
        public string? RoleName { get; }
        public int RoleLevel { get; }
    } 
}
