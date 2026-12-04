namespace Salon.Application.Locations.Commands.Common
{ 
    using FluentValidation;

    public class LocationCommandValidator<TCommand> : AbstractValidator<TCommand>
        where TCommand : LocationCommand<TCommand>
    {
        public LocationCommandValidator()
        {
            this.RuleFor(c => c.Name)
                .NotEmpty()
                .MaximumLength(100);

            this.RuleFor(c => c.Address)
                .NotEmpty()
                .MaximumLength(200);

            this.RuleFor(c => c.City)
                .NotEmpty()
                .MaximumLength(100);

            this.RuleFor(c => c.Country)
                .NotEmpty()
                .MaximumLength(100);

            this.RuleFor(c => c.Phone)
                .NotEmpty()
                .MaximumLength(30);

            this.RuleFor(c => c.TimeZone)
                .NotEmpty()
                .MaximumLength(100);

            this.RuleFor(c => c.WorkingHours)
                .NotEmpty();
        }
    }
}
