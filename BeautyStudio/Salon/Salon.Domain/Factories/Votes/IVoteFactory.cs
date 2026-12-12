using System;
using System.Collections.Generic;
using System.Text;

namespace Salon.Domain.Factories.Votes
{
    using Salon.Domain.Models.Votes;
    using SharedKernel.Domain.Abstractions;

    public interface IVoteFactory : IFactory<Vote>
    {
        IVoteFactory WithClient(int clientId);
        IVoteFactory WithEmployee(int employeeId);
        IVoteFactory WithService(int serviceId);
        IVoteFactory WithAppointment(int appointmentId);
        IVoteFactory WithScore(int score);
        IVoteFactory WithMessage(string? message);
    }
}
