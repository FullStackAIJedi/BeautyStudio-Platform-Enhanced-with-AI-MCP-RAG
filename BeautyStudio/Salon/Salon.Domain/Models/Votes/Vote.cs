namespace Salon.Domain.Models.Votes
{
    using Salon.Domain.Exceptions;
    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class Vote : Entity<int>, IAggregateRoot
    {
        internal Vote(
            int clientId, 
            int employeeId, 
            int serviceId, 
            int appointmentId, 
            int score, 
            string? message = null)
        {
            this.Validate(score);

            this.ClientId = clientId;
            this.EmployeeId = employeeId;
            this.ServiceId = serviceId;
            this.AppointmentId = appointmentId;
            this.Score = score;
            this.Message = message;
            this.CreatedAt = DateTime.UtcNow;
        }

        private Vote() { }

        public int ClientId { get; private set; }
        public int EmployeeId { get; private set; }
        public int ServiceId { get; private set; }
        public int AppointmentId { get; private set; }
        public int Score { get; private set; } // -3 до 3
        public string? Message { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private void Validate(int score)
        {
            if (score < -3 || score > 3)
                throw new InvalidVoteException("Score must be between -3 and 3.");
        }
    }
}
