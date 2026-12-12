namespace Identity.Application.Commands.CreateRole
{
    using MediatR;
    using SharedKernel.Results;

    public class CreateRoleCommand 
        : IRequest<Result<int>>
    {
        public CreateRoleCommand(
            string name, 
            string? description)
        {
            Name = name; 
            Description = description;
        }

        public string Name { get; } 
        public string? Description { get; }
    }
}