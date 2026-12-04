namespace Identity.Application.Commands.RemoveRole
{
    using SharedKernel.Results;
    using MediatR;

    public class RemoveRoleCommand : IRequest<Result>
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
