namespace Identity.Application.Commands.CreateRole
{
    public class RoleInputModel
    {
        public string Name { get; set; } = default!; 
        public string? Description { get; set; }
    }
}
