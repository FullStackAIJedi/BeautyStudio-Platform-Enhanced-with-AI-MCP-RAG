namespace Salon.Application.Services.Commands.Edit
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class EditServiceCommandHandler : IRequestHandler<EditServiceCommand, Result>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<EditServiceCommandHandler> logger;

        public EditServiceCommandHandler(
                    IServiceRepository serviceRepository,
                    ICurrentUser currentUser,
                    ILogger<EditServiceCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(EditServiceCommand request, CancellationToken cancellationToken)
        {
            var findResult = await this.serviceRepository.Find(request.Id, cancellationToken);
            if (findResult.IsFailure) 
                return findResult; 

            var service = findResult.Value;
            service.UpdateName(request.Name)
                   .UpdateDescription(request.Description)
                   .UpdateDuration(request.DurationMinutes)
                   .UpdatePrice(request.Price)
                   .UpdateCategory(request.CategoryId);

            await this.serviceRepository.Save(service, cancellationToken);
            this.logger.LogInformation(
                 "Service updated. ActorUserId: {ActorUserId}, ServiceId: {ServiceId}",
                 this.currentUser.UserId,
                 request.Id);

            return Result.Success();
        }
    }
}
