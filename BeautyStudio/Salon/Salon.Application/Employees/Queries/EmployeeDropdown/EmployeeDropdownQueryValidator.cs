namespace Salon.Application.Employees.Queries.EmployeeDropdown
{
    using FluentValidation;

    public class EmployeeDropdownQueryValidator
        : AbstractValidator<EmployeeDropdownQuery>
    {
        public EmployeeDropdownQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page must be greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.FirstName)
                .MaximumLength(50)
                .When(x => !string.IsNullOrWhiteSpace(x.FirstName))
                .WithMessage("First name cannot exceed 50 characters.");

            RuleFor(x => x.LastName)
                .MaximumLength(50)
                .When(x => !string.IsNullOrWhiteSpace(x.LastName))
                .WithMessage("Last name cannot exceed 50 characters.");
        }
    }
}
