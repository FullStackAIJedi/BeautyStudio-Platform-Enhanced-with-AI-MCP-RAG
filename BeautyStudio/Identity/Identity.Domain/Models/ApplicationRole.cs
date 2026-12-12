namespace Identity.Domain.Models
{ 
    using Identity.Domain.Exceptions; 
    using SharedKernel.Models;

    public class ApplicationRole 
        : Entity<int>
    {
        internal ApplicationRole(
            string name, 
            int roleLevel, 
            string? description = null)
        {
            this.Validate(name, roleLevel);
            this.Name = name;
            this.RoleLevel = roleLevel;
            this.Description = description;
        }

        private ApplicationRole()
        {
            this.Name = default!;
            this.RoleLevel = default!;
        }

        public string Name { get; private set; }
        public int RoleLevel { get; private set; }  
        public string? Description { get; private set; }

        private void Validate(
            string name, 
            int roleLevel)
        {
            Guard.ForStringLength<InvalidRoleException>(
                name,
                ModelConstants.Role.MinNameLength,
                ModelConstants.Role.MaxNameLength,
                nameof(this.Name)); 
        }

        public void Update(
            string name, 
            string? description = null)
        { 
            Name = name; 
            Description = description;
        }
    }
}
