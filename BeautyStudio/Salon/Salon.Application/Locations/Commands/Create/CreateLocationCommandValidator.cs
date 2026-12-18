namespace Salon.Application.Locations.Commands.Create
{ 
    using FluentValidation;
    using Salon.Application.Locations.Commands.Common;
    using Salon.Application.Locations.Commands.Create;

    public class CreateLocationCommandValidator : AbstractValidator<CreateLocationCommand>
    {
        //public CreateLocationCommandValidator()
        //    => this.Include(new LocationCommandValidator<CreateLocationCommand>());
    }
}
