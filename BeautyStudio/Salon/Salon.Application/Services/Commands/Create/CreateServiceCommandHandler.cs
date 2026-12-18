namespace Salon.Application.Services.Commands.Create
{
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Domain.Factories.Locations;
    using Salon.Domain.Factories.Services;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreateServiceCommandHandler 
        : IRequestHandler<CreateServiceCommand, Result<CreateServiceOutputModel>>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly IServiceFactory serviceFactory;
        private readonly ILocationServiceFactory locationServiceFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateServiceCommandHandler> logger;

        public CreateServiceCommandHandler(
            IServiceRepository serviceRepository,
            IServiceFactory serviceFactory,
            ILocationServiceFactory locationServiceFactory,
            ICurrentUser currentUser,
            ILogger<CreateServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.serviceFactory = serviceFactory;
            this.locationServiceFactory = locationServiceFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<CreateServiceOutputModel>> Handle(
            CreateServiceCommand request,
            CancellationToken cancellationToken)
        { 
            var service = serviceFactory
                .WithName(request.Name)
                .WithDescription(request.Description)
                .WithCategory(request.CategoryId)
                .Build();
             
            var locationService = locationServiceFactory
                .WithLocation(request.LocationId)
                .WithService(service)  
                .WithPrice(request.Price)
                .WithDuration(request.DurationMinutes)
                .WithIsAvailable(request.IsAvailable)
                .Build();

            service.AddLocationService(locationService);

            await serviceRepository.Save(
                service, 
                cancellationToken);

            logger.LogInformation(
                "Service created. ActorUserId: {ActorUserId}, ServiceId: {ServiceId}",
                currentUser.UserId,
                service.Id); 
              
            return Result<CreateServiceOutputModel>.Success(
                new CreateServiceOutputModel(service.Id));
        }
    }
}
