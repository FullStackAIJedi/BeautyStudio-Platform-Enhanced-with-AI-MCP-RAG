namespace Salon.Application.Services.Commands.Activate
{ 
    using MediatR;
    using SharedKernel.Results;
    using Microsoft.Extensions.Logging;

    public class ActivateServiceCommandHandler : IRequestHandler<ActivateServiceCommand, Result>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly ILogger<ActivateServiceCommandHandler> _logger;

        public ActivateServiceCommandHandler(
            IServiceRepository serviceRepository,
            ILogger<ActivateServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            _logger = logger;
        }

        public async Task<Result> Handle(ActivateServiceCommand request, CancellationToken cancellationToken)
        { 
            var findResult = await this.serviceRepository.Find(request.Id, cancellationToken);
            if (findResult.IsFailure) 
                return findResult; 

            var service = findResult.Value; 
            if (service.IsActive) 
                return Result.Success(); 

            service.Activate(); 

            await this.serviceRepository.Save(service, cancellationToken);

            this._logger.LogInformation(
                "Service activated. ServiceId: {ServiceId}",
                request.Id);

            return Result.Success();
        }
    }
}
