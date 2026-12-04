namespace Salon.Application.Services.Commands.Delete
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeleteServiceCommandHandler : IRequestHandler<DeleteServiceCommand, Result>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeleteServiceCommandHandler> logger;

        public DeleteServiceCommandHandler(
                    IServiceRepository serviceRepository,
                    ICurrentUser currentUser,
                    ILogger<DeleteServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
        {
            var result = await this.serviceRepository.Delete(request.Id, cancellationToken);
            if (result.IsFailure) 
                return result;

            this.logger.LogInformation(
                "Service deleted. ActorUserId: {ActorUserId}, ServiceId: {ServiceId}",
                this.currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
