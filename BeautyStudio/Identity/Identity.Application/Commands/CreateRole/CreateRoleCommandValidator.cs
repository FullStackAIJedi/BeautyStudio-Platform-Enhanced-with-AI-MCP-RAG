namespace Identity.Application.Commands.CreateRole
{
    using FluentValidation;
    using Identity.Domain.Models;

    public class CreateRoleCommandValidator
        : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            this.RuleFor(r => r.Name)
                .MinimumLength(ModelConstants.Role.MinNameLength)
                .MaximumLength(ModelConstants.Role.MaxNameLength)
                .NotEmpty(); 

            this.RuleFor(r => r.Description)
                .MaximumLength(ModelConstants.Role.MaxNameLength)
                .When(r => !string.IsNullOrWhiteSpace(r.Description));
        }
    }
}