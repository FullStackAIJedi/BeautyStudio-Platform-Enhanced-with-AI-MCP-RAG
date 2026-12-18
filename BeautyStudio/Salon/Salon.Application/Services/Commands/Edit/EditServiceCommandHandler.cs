namespace Salon.Application.Services.Commands.Edit
{
    using global::Salon.Domain.Factories.Locations;
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class EditServiceCommandHandler
        : IRequestHandler<EditServiceCommand, Result>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly ILocationServiceFactory locationServiceFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<EditServiceCommandHandler> logger;

        public EditServiceCommandHandler(
            IServiceRepository serviceRepository,
            ILocationServiceFactory locationServiceFactory,
            ICurrentUser currentUser,
            ILogger<EditServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.locationServiceFactory = locationServiceFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            EditServiceCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await serviceRepository
                .FindForEdit(request.Id, cancellationToken);

            if (findResult.IsFailure)
                return Result.Failure(findResult.Errors.ToArray());

            var service = findResult.Value;

            if (!string.IsNullOrWhiteSpace(request.Name))
                service.UpdateName(request.Name);

            if (!string.IsNullOrWhiteSpace(request.Description))
                service.UpdateDescription(request.Description);

            if (request.CategoryId.HasValue)
                service.UpdateCategory(request.CategoryId.Value);

            if (!request.LocationServiceId.HasValue)
                return Result.Failure(
                    Error.Validation(
                        "LocationServiceId.Required",
                        "LocationServiceId (old LocationId) is required."));

            var oldLocationId = request.LocationServiceId.Value;

            var locationService = service.LocationServices
                .FirstOrDefault(ls => ls.LocationId == oldLocationId);

            if (locationService is null)
            {
                logger.LogWarning(
                    "LocationService not found. ServiceId: {ServiceId}, " +
                        "OldLocationId: {OldLocationId}, Loaded: [{Loaded}]",
                    request.Id,
                    oldLocationId,
                    string.Join(", ", service.LocationServices
                        .Select(ls => $"{ls.Id}:Loc{ls.LocationId}")));

                return Result.Failure(
                    Error.NotFound(
                        "LocationService.NotFound",
                        $"Location service not found for " +
                            $"service {request.Id} and location {oldLocationId}."));
            }

            // 4. Ако е подадена НОВА LocationId — местим реда
            if (request.LocationId.HasValue && request.LocationId.Value != oldLocationId)
            {
                // Проверка дали вече няма LocationService за новата локация
                var alreadyExists = service.LocationServices
                    .Any(ls => ls.LocationId == request.LocationId.Value && ls.Id != locationService.Id);

                if (alreadyExists)
                    return Result.Failure(
                        Error.Conflict(
                            "LocationService.AlreadyExists",
                            $"Service {request.Id} already has " +
                                $"a location service at location {request.LocationId.Value}."));

                locationService.ChangeLocation(request.LocationId.Value);
            }

            // 5. Ъпдейтваме цена/продължителност/наличност само ако са подадени
            if (request.Price.HasValue || request.DurationMinutes.HasValue)
                locationService.Update(
                    request.Price,
                    request.DurationMinutes);

            if (request.IsAvailable.HasValue)
                locationService.SetAvailability(request.IsAvailable.Value);

            // 6. Записваме — EF Core прави UPDATE на съществуващия ред
            await serviceRepository.Save(service, cancellationToken);

            logger.LogInformation(
                "Service updated. ActorUserId: {ActorUserId}, ServiceId: " +
                    "{ServiceId}, LocationServiceId: {LocationServiceId}, OldLocationId: " +
                    "{OldLocationId}, NewLocationId: {NewLocationId}",
                currentUser.UserId,
                request.Id,
                locationService.Id,
                oldLocationId,
                locationService.LocationId);

            return Result.Success();
        }
    }
}