namespace Salon.Application.Locations.Commands.Create
{ 
    using Microsoft.Extensions.Logging;

    using MediatR;
 
    using Salon.Domain.Factories.Locations;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreateLocationCommandHandler
        : IRequestHandler<CreateLocationCommand, Result<CreateLocationOutputModel>>
    {
        private readonly ILocationRepository locationRepository;
        private readonly ILocationFactory locationFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateLocationCommandHandler> logger;

        public CreateLocationCommandHandler(
            ILocationRepository locationRepository,
            ILocationFactory locationFactory,
            ICurrentUser currentUser,
            ILogger<CreateLocationCommandHandler> logger)
        {
            this.locationRepository = locationRepository;
            this.locationFactory = locationFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<CreateLocationOutputModel>> Handle(
            CreateLocationCommand request,
            CancellationToken cancellationToken)
        { 
            var location = locationFactory
                .WithName(request.Name)
                .WithAddress(
                    request.Address,
                    request.City,
                    request.Country)
                .WithPhone(request.Phone)
                .WithTimeZone(request.TimeZone)
                .WithWorkingHours(request.WorkingHours)
                .WithAvailability(request.IsAvailable)
                .Build();

            await locationRepository.Save(
                location,
                cancellationToken);

            logger.LogInformation(
                "Location created. ActorUserId: " +
                    "{ActorUserId}, LocationId: {LocationId}",
                currentUser.UserId,
                location.Id);

            return Result<CreateLocationOutputModel>.Success(
                new CreateLocationOutputModel(location.Id));
        }
    }
}