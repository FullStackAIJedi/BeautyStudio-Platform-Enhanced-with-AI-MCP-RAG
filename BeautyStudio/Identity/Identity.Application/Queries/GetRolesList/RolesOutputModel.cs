namespace Identity.Application.Queries.GetRoles
{
    public class RolesOutputModel
    {
        public string Name { get; private set; }
        public int RoleLevel { get; private set; } // 0-10 
        public string? Description { get; private set; }
    }
}
