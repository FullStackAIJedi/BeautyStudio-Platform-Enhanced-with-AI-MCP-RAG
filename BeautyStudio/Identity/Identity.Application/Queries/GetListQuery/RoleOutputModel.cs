namespace Identity.Application.Queries.GetRolesList
{
    public class RoleOutputModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public int RoleLevel { get; set; }
        public string? Description { get; set; }
    }
}
