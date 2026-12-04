namespace Salon.Domain.Factories.Votes
{ 
    using Salon.Domain.Models.Votes;

    public class VoteFactory : IVoteFactory
    {
        private int clientId;
        private int employeeId;
        private int serviceId;
        private int appointmentId;
        private int score;
        private string? message;

        public IVoteFactory WithClient(int clientId) { this.clientId = clientId; return this; }
        public IVoteFactory WithEmployee(int employeeId) { this.employeeId = employeeId; return this; }
        public IVoteFactory WithService(int serviceId) { this.serviceId = serviceId; return this; }
        public IVoteFactory WithAppointment(int appointmentId) { this.appointmentId = appointmentId; return this; }
        public IVoteFactory WithScore(int score) { this.score = score; return this; }
        public IVoteFactory WithMessage(string? message) { this.message = message; return this; }

        public Vote Build() => new Vote(clientId, employeeId, serviceId, appointmentId, score, message);
    }
}
