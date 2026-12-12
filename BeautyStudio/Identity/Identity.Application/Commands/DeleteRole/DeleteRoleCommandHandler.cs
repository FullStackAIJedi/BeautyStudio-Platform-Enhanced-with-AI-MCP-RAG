namespace Identity.Application.Commands.DeleteRole
{
    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results; 

    public class DeleteRoleCommandHandler
        : IRequestHandler<DeleteRoleCommand, Result<int>>
    {
        private readonly IIdentity identity; 
        public DeleteRoleCommandHandler(IIdentity identity)
            => this.identity = identity;

        public async Task<Result<int>> Handle(
            DeleteRoleCommand request,
            CancellationToken cancellationToken)
                => await identity.DeleteRole(request.Id);
    }
}