namespace SharedKernel.Messages
{
    public record UserRegisteredEvent
    {
        public int UserId { get; init; }  
        public string Email { get; init; } = default!;
        public string FirstName { get; init; } = default!;
        public string LastName { get; init; } = default!;
        public string Avatar { get; init; } = default!;
        public string? PhoneNumber { get; init; } 
    }
}
