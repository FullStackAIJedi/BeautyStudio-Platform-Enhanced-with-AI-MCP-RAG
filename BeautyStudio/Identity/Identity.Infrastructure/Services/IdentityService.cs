namespace Identity.Infrastructure.Services
{
    using Microsoft.Extensions.Logging;

    using Identity.Domain.Factories.Roles;
    using Identity.Domain.Factories.User;

    using Identity.Application.Users;
    using Identity.Application.Common;
    using Identity.Application.Commands;
    using Identity.Application.Commands.ChangePassword;
    using Identity.Application.Commands.CreateRole;
    using Identity.Application.Commands.LoginUser;
 
    using SharedKernel.Abstractions.Messaging;
    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Results;

    public class IdentityService : IIdentity
    {
        private readonly IUserRepository userRepository;
        private readonly IUserFactory userFactory;
        private readonly IRoleFactory roleFactory;
        private readonly IPasswordHasher passwordHasher;
        private readonly ITokenGenerator tokenGenerator;
        private readonly ILogger<IdentityService> logger;
        private readonly IEventBus _eventBus;

        public IdentityService(
            IUserRepository userRepository,
            IUserFactory userFactory,
            IRoleFactory roleFactory,
            IPasswordHasher passwordHasher,
            ITokenGenerator tokenGenerator,
            ILogger<IdentityService> logger,
            IEventBus eventBus)
        {
            this.userRepository = userRepository;
            this.userFactory = userFactory;
            this.roleFactory = roleFactory;
            this.passwordHasher = passwordHasher;
            this.tokenGenerator = tokenGenerator;
            this.logger = logger;
            this._eventBus = eventBus;
        }

        public async Task<Result<IUser>> RegisterClient(
            UserInputModel input)
        {
            if (await userRepository.Exists(input.Email))
                return Result<IUser>.Failure(
                    Error.Conflict(
                        "User.EmailExists", 
                        "Email is already taken."));

            var passwordHash = passwordHasher
                .HashPassword(input.Password);

            var user = userFactory
                .WithEmail(input.Email)
                .WithUserName(input.UserName)
                .WithFirstName(input.FirstName)
                .WithLastName(input.LastName) 
                .WithAvatar(input.Avatar ?? string.Empty)
                .WithPhoneNumber(input.PhoneNumber ?? string.Empty)
                .WithPasswordHash(passwordHash)
                .Build();

            user.AddRole(input.RoleId); //ef save after save userId inside
            await userRepository.Save(user);

            await _eventBus.PublishAsync(
                new SharedKernel.Messages.
                    UserRegisteredEvent
                    {
                        UserId = user.Id,  
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Avatar = user.Avatar,
                        PhoneNumber = user.PhoneNumber 
                    });

            return Result<IUser>.Success(
                new User(user.Id, string.Empty));
        }

        public async Task<Result<IUser>> RegisterEmployee(
            UserInputModel input, 
            int roleId = 0)
        {
            Console.WriteLine($"[RegisterEmployee] START " +
                $"Email={input.Email} input.RoleId={input.RoleId} " +
                $"param roleId={roleId}");

            if (roleId < 0 || roleId > 10)
                return Result<IUser>.Failure(
                    Error.Validation("User.InvalidRole", 
                        "Invalid role for employee."));

            if (await userRepository.Exists(input.Email))
                return Result<IUser>.Failure(
                    Error.Conflict("User.EmailExists", 
                        "Email is already taken."));

            var passwordHash = passwordHasher
                .HashPassword(input.Password);

            var user = userFactory
                .WithEmail(input.Email)
                .WithUserName(input.UserName)
                .WithFirstName(input.FirstName)
                .WithLastName(input.LastName)
                .WithAvatar(input.Avatar ?? string.Empty)
                .WithPhoneNumber(input.PhoneNumber ?? string.Empty)
                .WithPasswordHash(passwordHash)
                .Build();

            user.AddRole(input.RoleId); //ef save after save userId inside
            await userRepository.Save(user);

            await _eventBus.PublishAsync(
                new SharedKernel.Messages.EmployeeRegisteredEvent
                {
                    UserId = user.Id,
                    RoleId = input.RoleId,
                    LocationId = input.LocationId,
                    Email = user.Email,
                    UserName = user.UserName, 
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Avatar = user.Avatar,
                    PhoneNumber = user.PhoneNumber 
                });

            return Result<IUser>.Success(
                new User(user.Id, string.Empty));
        }

        public async Task<Result<LoginSuccessModel>> Login(LoginUserModel input)
        {
            var user = await userRepository
                .FindByEmail(input.Email);

            if (user == null)
            {
                logger.LogWarning(
                    "Login failed. Reason: Invalid credentials.");

                return Result<LoginSuccessModel>.Failure(
                    Error.Unauthorized(
                        "User.InvalidCredentials",
                        "Invalid credentials."));
            }

            var valid = passwordHasher.VerifyPassword(
                input.Password, 
                user.PasswordHash);

            if (!valid)
            {
                logger.LogWarning(
                    "Login failed. UserId: {UserId}, " +
                    "Reason: Invalid credentials.",
                    user.Id);

                return Result<LoginSuccessModel>.Failure(
                    Error.Unauthorized(
                        "User.InvalidCredentials",
                        "Invalid credentials."));
            }

            user.RecordLogin();
            await userRepository.Save(user);

            var role = user.UserRoles.FirstOrDefault()?.Role;
            var roleName = role?.Name ?? "Client";
            var roleLevel = role?.RoleLevel ?? 0;

            var token = await tokenGenerator
                .GenerateToken(user, roleName, roleLevel);

            logger.LogInformation(
                "User authenticated successfully. " +
                "UserId: {UserId}, RoleName: {RoleName}",
                user.Id,
                roleName);

            return Result<LoginSuccessModel>
                .Success(new LoginSuccessModel(
                user.Id,
                token,
                roleName,
                roleLevel));
        }
  
        public async Task<Result> ChangePassword(
            ChangePasswordInputModel input)
        {
            var user = await userRepository.Find(input.UserId);
            if (user == null)
                return Result.Failure(
                    Error.NotFound("User.NotFound", 
                        "User not found."));

            if (!passwordHasher.VerifyPassword(
                input.CurrentPassword,
                user.PasswordHash))
            {
                logger.LogWarning(
                    "Password change failed. Reason: " +
                    "Invalid current password. UserId: {UserId}",
                    input.UserId);

                return Result.Failure(
                    Error.Validation(
                        "User.InvalidPassword",
                        "Current password is incorrect."));
            }

            user.UpdatePassword(
                passwordHasher.HashPassword(input.NewPassword));

            await userRepository.Save(user);

            return Result.Success();
        }

        public async Task<Result> AssignRole(
            int userId, 
            int roleId)
        {
            var user = await userRepository
                .Find(userId);

            if (user == null)
                return Result.Failure(
                    Error.NotFound("User.NotFound", "User not found."));

            return Result.Success();
        }

        public async Task<Result> RemoveRole(
            int userId, 
            int roleId) 
            => Result.Success(); 

        public async Task<Result> EditProfile(
            int userId,
            string? firstName,
            string? lastName,
            string? avatar,
            string? email,
            string? phoneNumber,
            string? userName)
        {
            Console.WriteLine("[IDENTITY SERVICE] EditProfile START"); 
            Console.WriteLine($"[IDENTITY SERVICE] UserId={userId}");
            Console.WriteLine($"[IDENTITY SERVICE] FirstName={firstName}");
            Console.WriteLine($"[IDENTITY SERVICE] LastName={lastName}");
            Console.WriteLine($"[IDENTITY SERVICE] Email={email}");
            Console.WriteLine($"[IDENTITY SERVICE] UserName={userName}");

            var user = await userRepository
                .Find(userId);

            if (user == null)
            {
                Console.WriteLine(
                    $"[IDENTITY SERVICE] USER NOT FOUND | UserId={userId}");

                return Result.Failure(
                    Error.NotFound(
                        "User.NotFound", 
                        "User not found."));
            }

            Console.WriteLine(
                $"[IDENTITY SERVICE] USER FOUND | " +
                $"Id={user.Id} | Email={user.Email}");

            Console.WriteLine("[IDENTITY SERVICE] " +
                "BEFORE UpdateProfile");

            user.UpdateProfile(
                firstName,
                lastName,
                avatar,
                phoneNumber,
                email,
                userName);

            Console.WriteLine("[IDENTITY SERVICE] AFTER UpdateProfile");
            Console.WriteLine("[IDENTITY SERVICE] BEFORE Repository.Save");

            await userRepository.Save(user);

            Console.WriteLine("[IDENTITY SERVICE] AFTER Repository.Save");

            return Result.Success();
        }

        public async Task<Result> VerifyEmail(int userId)
        {
            var user = await userRepository.Find(userId);

            if (user == null)
                return Result.Failure(
                    Error.NotFound("User.NotFound", 
                        "User not found."));

            if (user.EmailVerified)
                return Result.Failure(
                    Error.Conflict(
                        "User.EmailAlreadyVerified",
                        "Email is already verified."));

            user.VerifyEmail();

            await userRepository.Save(user);

            logger.LogInformation(
                "Email verification status updated. " +
                "UserId: {UserId}",
                userId);

            return Result.Success();
        }

        public async Task<Result> VerifyPhone(int userId)
        {
            var user = await userRepository.Find(userId);

            if (user == null)
                return Result.Failure(
                    Error.NotFound("User.NotFound", 
                    "User not found."));

            if (user.PhoneVerified)
                return Result.Failure(
                    Error.Conflict(
                        "User.PhoneAlreadyVerified",
                        "Phone number is already verified."));

            user.VerifyPhone();

            await userRepository.Save(user);

            logger.LogInformation(
                "Phone verification status updated. " +
                "UserId: {UserId}",
                userId);

            return Result.Success();
        } 

        public async Task<Result<int>> CreateRole(RoleInputModel input)
        {
            var roleLevel = await userRepository.GetNextNumber();
            var role = roleFactory
                .WithName(input.Name)
                .WithRoleLevel(roleLevel + 1)
                .WithDescription(input.Description)
                .Build();

            await userRepository.Add(role); 
            await userRepository.Save();

            return Result<int>.Success(role.Id);
        }

        public async Task<Result<int>> EditRole(
            int id,
            RoleInputModel input)
        {
            var role = await userRepository.FindRole(id);

            if (role == null)
                return Result<int>.Failure(
                    Error.NotFound("Role.NotFound", "Role not found."));

            role.Update(
                input.Name, 
                input.Description);

            await userRepository.Save();

            return Result<int>.Success(role.Id);
        }

        public async Task<Result<int>> DeleteRole(int id)
        {
            var role = await userRepository.FindRole(id);

            if (role == null)
                return Result<int>.Failure(
                    Error.NotFound("Role.NotFound", "Role not found."));

            if (await userRepository.HasUsersWithRole(role.Id))
                return Result<int>.Failure(
                    Error.Conflict(
                        "Role.HasUsers",
                        "Cannot delete a role assigned to users."));

            await userRepository.Delete(role);
            await userRepository.Save();

            return Result<int>.Success(role.Id);
        }
    }

    internal record User(int UserId, string Token) : IUser;
}