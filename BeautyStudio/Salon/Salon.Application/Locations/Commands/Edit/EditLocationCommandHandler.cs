namespace Salon.Application.Locations.Commands.Edit
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class EditLocationCommandHandler : IRequestHandler<EditLocationCommand, Result>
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

        public async Task<Result> Handle(EditLocationCommand request, CancellationToken cancellationToken)
        {
            var findResult = await this.locationRepository.Find(request.Id, cancellationToken);
            if (findResult.IsFailure) return findResult;

            var location = findResult.Value;
            location.UpdateName(request.Name)
                    .UpdateAddress(request.Address, request.City, request.Country)
                    .UpdateContact(request.Phone)
                    .UpdateTimeZone(request.TimeZone)
                    .UpdateWorkingHours(request.WorkingHours)
                    .SetAvailability(request.IsAvailable);

            await this.locationRepository.Save(location, cancellationToken);

            this.logger.LogInformation(
                "Location updated. ActorUserId: {ActorUserId}, LocationId: {LocationId}",
                this.currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
