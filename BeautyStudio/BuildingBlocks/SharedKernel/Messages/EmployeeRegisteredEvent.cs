namespace SharedKernel.Messages
{
    public record EmployeeRegisteredEvent
    {
        public int UserId { get; init; }
        public int RoleId { get; set; }
        public string Email { get; init; } = default!;
        public string FirstName { get; init; } = default!;
        public string LastName { get; init; } = default!; 
        public string Avatar { get; init; } = default!;
        public int LocationId { get; init; }
        public string? UserName { get; init; }  
        public string? PhoneNumber { get; init; } 
    }
}
