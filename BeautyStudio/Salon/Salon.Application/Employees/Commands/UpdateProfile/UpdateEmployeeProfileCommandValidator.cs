namespace Salon.Application.Employees.Commands.UpdateProfile
{
    using FluentValidation;

    public class UpdateEmployeeProfileCommandValidator
        : AbstractValidator<UpdateEmployeeProfileCommand>
    {
        public UpdateEmployeeProfileCommandValidator()
        {
            RuleFor(u => u.FirstName)
                .NotEmpty()
                .MaximumLength(50)
                .When(u => u.FirstName is not null);

            RuleFor(u => u.LastName)
                .NotEmpty()
                .MaximumLength(50)
                .When(u => u.LastName is not null);

            RuleFor(u => u.Bio)
                .MaximumLength(1000)
                .When(u => u.Bio is not null);

            RuleFor(u => u.Email)
                .EmailAddress()
                .MaximumLength(255)
                .When(u => u.Email is not null);

            RuleFor(u => u.UserName)
                .NotEmpty()
                .MaximumLength(50)
                .When(u => u.UserName is not null);

            RuleFor(u => u.PhoneNumber)
                .MaximumLength(20)
                .When(u => u.PhoneNumber is not null);

            RuleFor(u => u.ProfilePhotoUrl)
                .MaximumLength(500)
                .When(u => u.ProfilePhotoUrl is not null);

            RuleFor(u => u.ExperienceYears)
                .GreaterThanOrEqualTo(0)
                .When(u => u.ExperienceYears.HasValue);

            RuleFor(u => u.EmploymentStatus)
                .GreaterThanOrEqualTo(0)
                .When(u => u.EmploymentStatus.HasValue);

        }
    }
}
