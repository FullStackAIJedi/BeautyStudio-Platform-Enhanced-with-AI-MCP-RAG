namespace Identity.Domain.Models
{  
    using Identity.Domain.Exceptions;

    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class ApplicationUser 
        : Entity<int>, IAggregateRoot
    {
        private readonly HashSet<UserRole> userRoles;

        internal ApplicationUser(
            string email,
            string avatar,
            string userName,
            string firstName,
            string lastName,
            string phoneNumber,
            string passwordHash)
        {
            this.Validate(
                email, 
                userName, 
                firstName, 
                lastName);

            this.Email = email;
            this.Avatar = avatar;
            this.UserName = userName;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.PhoneNumber = phoneNumber; 
            this.PasswordHash = passwordHash;
            this.CreatedAt = DateTime.UtcNow;
            this.IsActive = true;
            this.IsBlocked = false;

            this.userRoles = new HashSet<UserRole>();
        }

        private ApplicationUser()
        {
            this.Email = default!;
            this.Avatar = default!;
            this.UserName = default!;
            this.FirstName = default!;
            this.LastName = default!;
            this.PhoneNumber = default!;

            this.PasswordHash = default!;
            this.userRoles = new HashSet<UserRole>();
        }

        public string Email { get; private set; }
        public string Avatar { get; private set; }
        public string UserName { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string PhoneNumber { get; private set; }

        public string PasswordHash { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public DateTime? LastLoginAt { get; private set; }

        public bool IsActive { get; private set; }
        public bool IsBlocked { get; private set; }
        public bool EmailVerified { get; private set; }
        public bool PhoneVerified { get; private set; }

        //public IReadOnlyCollection<UserRole> UserRoles => this.userRoles.ToList().AsReadOnly();
        public IReadOnlyCollection<UserRole> UserRoles => this.userRoles;

        public void AddRole(int roleId)
        {
            if (roleId < 0)
                throw new InvalidUserException("RoleId must be positive or 0.");

            if (userRoles.Any(x => x.RoleId == roleId))
                throw new InvalidUserException("User already has this role.");

            userRoles.Add(new UserRole(roleId));
        }
         
        public void UpdatePassword(string passwordHash)
        {
            ArgumentException
                .ThrowIfNullOrWhiteSpace(passwordHash);

            PasswordHash = passwordHash;
            UpdatedAt = DateTime.UtcNow;
        }
  
        public void UpdateProfile(
            string? firstName,
            string? lastName,
            string? avatar,
            string? phoneNumber, 
            string? email, 
            string? userName)
        { 
            if (firstName is not null)
            {
                ValidateName(firstName, nameof(FirstName));
                FirstName = firstName;
            }

            if (lastName is not null)
            {
                ValidateName(lastName, nameof(LastName));
                LastName = lastName;
            }

            if (avatar is not null)
                Avatar = avatar;

            if (phoneNumber is not null &&
                !string.Equals(PhoneNumber, phoneNumber, 
                StringComparison.Ordinal))
            {
                PhoneNumber = phoneNumber;
                PhoneVerified = false;
            }

            if (email is not null &&
                !string.Equals(Email, email, 
                StringComparison.OrdinalIgnoreCase))
            {
                Email = email;
                EmailVerified = false;
            }

            if (userName is not null)
                UserName = userName;

            UpdatedAt = DateTime.UtcNow;
        }

        public void RecordLogin()
        {
            LastLoginAt = DateTime.UtcNow;
        }
         
        public void Block()
        {
            if (IsBlocked)
                return;

            IsBlocked = true;
            UpdatedAt = DateTime.UtcNow;
        }
         
        public void Unblock()
        {
            if (!IsBlocked)
                return;

            IsBlocked = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void VerifyEmail()
        {
            EmailVerified = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void VerifyPhone()
        {
            PhoneVerified = true;
            UpdatedAt = DateTime.UtcNow;
        }

        //public void AddRole(UserRole role) => this.userRoles.Add(role);
        
        private void Validate(
            string email, 
            string userName, 
            string firstName, 
            string lastName)
        {
            Guard.ForStringLength<InvalidUserException>(
                email,
                ModelConstants.User.MinEmailLength,
                ModelConstants.User.MaxEmailLength,
                nameof(Email));

            Guard.ForStringLength<InvalidUserException>(
                userName,
                ModelConstants.User.MinUserNameLength,
                ModelConstants.User.MaxUserNameLength,
                nameof(this.UserName));

            ValidateName(firstName, nameof(FirstName));
            ValidateName(lastName, nameof(LastName));
        }

        private void ValidateName(string name, string propertyName)
            => Guard.ForStringLength<InvalidUserException>(
                name,
                ModelConstants.User.MinNameLength,
                ModelConstants.User.MaxNameLength,
                propertyName);
    }
}
