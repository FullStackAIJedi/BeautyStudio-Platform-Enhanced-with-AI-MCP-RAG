using System;
using System.Collections.Generic;
using System.Text;

namespace Salon.Application.Votes.Commands.Create
{ 

    using FluentValidation;

    public class CreateVoteCommandValidator : AbstractValidator<CreateVoteCommand>
    {
        public CreateVoteCommandValidator()
        {
            this.RuleFor(v => v.EmployeeId).GreaterThan(0);
            this.RuleFor(v => v.ServiceId).GreaterThan(0);
            this.RuleFor(v => v.AppointmentId).GreaterThan(0);
            this.RuleFor(v => v.Score).InclusiveBetween(-3, 3);
            this.RuleFor(v => v.Message).MaximumLength(500);
        }
    }
}
