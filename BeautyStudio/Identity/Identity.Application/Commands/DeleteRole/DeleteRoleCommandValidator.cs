namespace Identity.Application.Commands.DeleteRole
{
    using FluentValidation;

    public class DeleteRoleCommandValidator
        : AbstractValidator<DeleteRoleCommand>
    {
        public DeleteRoleCommandValidator()
        {
            this.RuleFor(r => r.Id)
                .GreaterThan(0);
        }
    }
}