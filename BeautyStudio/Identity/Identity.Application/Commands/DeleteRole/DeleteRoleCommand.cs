namespace Identity.Application.Commands.DeleteRole
{
    using MediatR;
    using SharedKernel.Results;

    public class DeleteRoleCommand : IRequest<Result<int>>
    {
        public DeleteRoleCommand(int id)
            => Id = id;

        public int Id { get; }
    }
}