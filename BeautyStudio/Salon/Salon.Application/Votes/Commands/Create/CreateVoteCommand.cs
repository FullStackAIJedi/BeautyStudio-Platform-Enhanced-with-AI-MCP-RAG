namespace Salon.Application.Votes.Commands.Create
{ 
    using MediatR;
    using SharedKernel.Results;

    public class CreateVoteCommand : IRequest<Result>
    {
        public int EmployeeId { get; set; }
        public int ServiceId { get; set; }
        public int AppointmentId { get; set; }
        public int Score { get; set; }
        public string? Message { get; set; }
    }
}
