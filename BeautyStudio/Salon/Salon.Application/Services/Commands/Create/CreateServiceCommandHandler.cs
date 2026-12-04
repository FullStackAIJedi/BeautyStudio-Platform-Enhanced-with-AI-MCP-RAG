namespace Salon.Application.Services.Commands.Create
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Domain.Factories.Services;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, Result<CreateServiceOutputModel>>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly IServiceFactory serviceFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateServiceCommandHandler> logger;

        public CreateServiceCommandHandler(
            IServiceRepository serviceRepository,
            IServiceFactory serviceFactory,
            ICurrentUser currentUser,
            ILogger<CreateServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.serviceFactory = serviceFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<CreateServiceOutputModel>> Handle(
            CreateServiceCommand request, 
            CancellationToken cancellationToken)
        { 
            var service = this.serviceFactory
                .WithName(request.Name)
                .WithDescription(request.Description)
                .WithDuration(request.DurationMinutes)
                .WithPrice(request.Price)
                .WithCategory(request.CategoryId)
                .Build();

            await this.serviceRepository.Save(service, cancellationToken);

            this.logger.LogInformation(
                "Service created. ActorUserId: {ActorUserId}, ServiceId: {ServiceId}",
                this.currentUser.UserId,
                service.Id);
            return Result<CreateServiceOutputModel>.Success(new CreateServiceOutputModel(service.Id));
        }
    }
}
