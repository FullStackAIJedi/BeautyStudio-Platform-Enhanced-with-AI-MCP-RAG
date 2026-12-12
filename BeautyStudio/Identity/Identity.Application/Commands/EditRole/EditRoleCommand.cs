namespace Identity.Application.Commands.EditRole
{
    using MediatR;
    using SharedKernel.Results;

    public class EditRoleCommand : IRequest<Result<int>>
    {
        public EditRoleCommand(
            int id,
            string name,
            int roleLevel,
            string? description)
        {
            Id = id;
            Name = name;
            RoleLevel = roleLevel;
            Description = description;
        }

        public int Id { get; }
        public string Name { get; }
        public int RoleLevel { get; }
        public string? Description { get; }
    }
}