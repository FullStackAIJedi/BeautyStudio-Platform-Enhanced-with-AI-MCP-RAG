namespace Salon.Application.Locations.Commands.Delete
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeleteLocationCommandHandler 
        : IRequestHandler<DeleteLocationCommand, Result>
    {
        private readonly ILocationRepository locationRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeleteLocationCommandHandler> logger;

        public DeleteLocationCommandHandler(
            ILocationRepository locationRepository,
            ICurrentUser currentUser,
            ILogger<DeleteLocationCommandHandler> logger)
        {
            this.locationRepository = locationRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            DeleteLocationCommand request,
            CancellationToken cancellationToken)
        {
            var result = await locationRepository.Delete(
                request.Id,
                cancellationToken);

            if (result.IsFailure)
                return result;

            logger.LogInformation(
                "Location deleted. ActorUserId: " +
                    "{ActorUserId}, LocationId: {LocationId}",
                currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
