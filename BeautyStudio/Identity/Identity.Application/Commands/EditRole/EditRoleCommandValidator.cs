namespace Identity.Application.Commands.EditRole
{
    using FluentValidation;
    using Identity.Domain.Models;

    public class EditRoleCommandValidator
        : AbstractValidator<EditRoleCommand>
    {
        public EditRoleCommandValidator()
        {
            this.RuleFor(r => r.Id)
                .GreaterThan(0);

            this.RuleFor(r => r.Name)
                .MinimumLength(ModelConstants.Role.MinNameLength)
                .MaximumLength(ModelConstants.Role.MaxNameLength)
                .NotEmpty();

            this.RuleFor(r => r.RoleLevel)
                .InclusiveBetween(0, 10);

            this.RuleFor(r => r.Description)
                .MaximumLength(ModelConstants.Role.MaxNameLength)
                .When(r => !string.IsNullOrWhiteSpace(r.Description));
        }
    }
}