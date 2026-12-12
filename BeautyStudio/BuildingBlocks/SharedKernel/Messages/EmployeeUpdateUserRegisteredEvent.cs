namespace SharedKernel.Messages
{
    public record EmployeeUpdateUserRegisteredEvent
    {
        public int UserId { get; init; } 
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? Avatar { get; init; }
        public string? PhoneNumber { get; init; }
        public string? Email { get; init; }
        public string? UserName { get; init; }  
    }
}
