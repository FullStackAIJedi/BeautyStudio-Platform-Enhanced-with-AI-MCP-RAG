namespace Salon.Application.Locations.Commands.Edit
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using SharedKernel.Results;
    using SharedKernel.Security;

    public class EditLocationCommandHandler 
        : IRequestHandler<EditLocationCommand, Result>
    {
        private readonly ILocationRepository locationRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<EditLocationCommandHandler> logger;

        public EditLocationCommandHandler(
            ILocationRepository locationRepository,
            ICurrentUser currentUser,
            ILogger<EditLocationCommandHandler> logger)
        {
            this.locationRepository = locationRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            EditLocationCommand request, 
            CancellationToken cancellationToken)
        {
            var findResult = await locationRepository

                .Find(request.Id, cancellationToken);
            if (findResult.IsFailure) return findResult;

            var location = findResult.Value;
            location.UpdateName(request.Name)
                .UpdateAddress(
                    request.Address, 
                    request.City, 
                    request.Country)
                .UpdateContact(request.Phone)
                .UpdateTimeZone(request.TimeZone)
                .UpdateWorkingHours(request.WorkingHours)
                .SetAvailability(request.IsAvailable);

            await locationRepository.Save(location, cancellationToken);

            logger.LogInformation(
                "Location updated. ActorUserId: " +
                    "{ActorUserId}, LocationId: {LocationId}",
                currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
