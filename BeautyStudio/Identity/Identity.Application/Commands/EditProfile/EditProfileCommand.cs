namespace Identity.Application.Commands.EditProfile
{
    using MediatR;
    using SharedKernel.Results;

    public class EditProfileCommand : IRequest<Result>
    {
        public int UserId { get; set; } = default!;
        public string? FirstName { get; set; } 
        public string? LastName { get; set; } 
        public string? Avatar { get; set; } 
        public string? PhoneNumber { get; set; } 
        public string? Email { get; set; } 
        public string? UserName { get; set; } 
    }
}
