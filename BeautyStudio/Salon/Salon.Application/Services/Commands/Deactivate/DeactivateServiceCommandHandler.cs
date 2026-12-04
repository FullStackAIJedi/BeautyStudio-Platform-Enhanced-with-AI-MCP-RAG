namespace Salon.Application.Services.Commands.Deactivate
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeactivateServiceCommandHandler : IRequestHandler<DeactivateServiceCommand, Result>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeactivateServiceCommandHandler> logger;

        public DeactivateServiceCommandHandler(
            IServiceRepository serviceRepository,
            ICurrentUser currentUser,
            ILogger<DeactivateServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(DeactivateServiceCommand request, CancellationToken cancellationToken)
        { 
            var findResult = await this.serviceRepository.Find(request.Id, cancellationToken);
            if (findResult.IsFailure) 
                return findResult; 

            var service = findResult.Value;

            if (!service.IsActive) 
                return Result.Success();
           
            service.Deactivate();  

            await this.serviceRepository.Save(service, cancellationToken);
            this.logger.LogInformation(
                "Service deactivated. ActorUserId: {ActorUserId}, ServiceId: {ServiceId}",
                this.currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
