namespace Identity.Application.Commands
{
    public abstract class UserInputModel
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Avatar { get; set; } = default!;
        public int RoleId { get; set; } 
        public int LocationId { get; set; } 
    }
}
