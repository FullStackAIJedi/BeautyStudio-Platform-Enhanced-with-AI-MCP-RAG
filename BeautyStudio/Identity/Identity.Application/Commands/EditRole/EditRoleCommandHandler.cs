namespace Identity.Application.Commands.EditRole
{
    using MediatR;

    using Identity.Application.Commands.CreateRole;
    using Identity.Application.Common;
    using SharedKernel.Results;

    public class EditRoleCommandHandler
        : IRequestHandler<EditRoleCommand, Result<int>>
    {
        private readonly IIdentity identity;

        public EditRoleCommandHandler(IIdentity identity)
            => this.identity = identity;

        public async Task<Result<int>> Handle(
            EditRoleCommand request,
            CancellationToken cancellationToken)
            => await identity.EditRole(
                request.Id,
                new RoleInputModel
                {
                    Name = request.Name, 
                    Description = request.Description
                });
    }
}