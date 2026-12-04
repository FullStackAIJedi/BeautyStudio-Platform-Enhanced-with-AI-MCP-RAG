namespace Salon.Application.Categories.Commands.Delete
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeleteCategoryCommandHandler> logger;

        public DeleteCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            ICurrentUser currentUser,
            ILogger<DeleteCategoryCommandHandler> logger)
        {
            this.categoryRepository = categoryRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            DeleteCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.categoryRepository.Delete(
                request.Id,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Category deleted. ActorUserId: {ActorUserId}, CategoryId: {CategoryId}",
                this.currentUser.UserId,
                request.Id);

            return Result.Success();
        }
    }
}
