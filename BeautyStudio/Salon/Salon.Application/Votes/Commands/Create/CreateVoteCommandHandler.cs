namespace Salon.Application.Votes.Commands.Create
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Clients;
    using Salon.Domain.Factories.Votes;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreateVoteCommandHandler : IRequestHandler<CreateVoteCommand, Result>
    {
        private readonly IVoteRepository voteRepository;
        private readonly IClientRepository clientRepository;
        private readonly IVoteFactory voteFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateVoteCommandHandler> _logger;

        public CreateVoteCommandHandler(
            IVoteRepository voteRepository,
            IClientRepository clientRepository,
            IVoteFactory voteFactory,
            ICurrentUser currentUser,
            ILogger<CreateVoteCommandHandler> logger)
        {
            this.voteRepository = voteRepository;
            this.clientRepository = clientRepository;
            this.voteFactory = voteFactory;
            this.currentUser = currentUser;
            _logger = logger;
        }

        public async Task<Result> Handle(CreateVoteCommand request, CancellationToken cancellationToken)
        {
            var clientResult = await this.clientRepository.FindByUserId(this.currentUser.UserId, cancellationToken);
            if (clientResult.IsFailure)
                return Result.Failure(Error.Forbidden("Vote.ClientOnly", "Only registered clients can vote."));

            var client = clientResult.Value;

            var hasPaidResult = await this.voteRepository.HasPaidForAppointment(client.Id, request.AppointmentId, cancellationToken);
            if (hasPaidResult.IsFailure || !hasPaidResult.Value)
                return Result.Failure(Error.Forbidden("Vote.PaymentRequired", "You can only vote for paid services."));

            var hasVotedResult = await this.voteRepository.HasVotedForAppointment(request.AppointmentId, cancellationToken);
            if (hasVotedResult.IsSuccess && hasVotedResult.Value)
                return Result.Failure(Error.Conflict("Vote.AlreadyVoted", "You have already voted for this appointment."));

            var vote = this.voteFactory
                .WithClient(client.Id)
                .WithEmployee(request.EmployeeId)
                .WithService(request.ServiceId)
                .WithAppointment(request.AppointmentId)
                .WithScore(request.Score)
                .WithMessage(request.Message)
                .Build();

            await this.voteRepository.Save(vote, cancellationToken);
            this._logger.LogInformation(
                "Vote created. ActorUserId: {ActorUserId}, ClientId: {ClientId}, EmployeeId: {EmployeeId}, AppointmentId: {AppointmentId}, Score: {Score}",
                this.currentUser.UserId,
                client.Id,
                request.EmployeeId,
                request.AppointmentId,
                request.Score);

            return Result.Success();
        }
    }
}
