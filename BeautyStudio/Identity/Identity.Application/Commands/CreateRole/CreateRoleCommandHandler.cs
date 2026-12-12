namespace Identity.Application.Commands.CreateRole
{
    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results; 

    public class CreateRoleCommandHandler
        : IRequestHandler<CreateRoleCommand, Result<int>>
    {
        private readonly IIdentity identity; 
        public CreateRoleCommandHandler(IIdentity identity)
            => this.identity = identity;

        public async Task<Result<int>> Handle(
            CreateRoleCommand request,
            CancellationToken cancellationToken)
                => await identity.CreateRole(
                    new RoleInputModel
                    {
                        Name = request.Name, 
                        Description = request.Description
                    });
    }
}