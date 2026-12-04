namespace Salon.Application.Categories.Commands.Edit
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class EditCategoryCommandHandler : IRequestHandler<EditCategoryCommand, Result>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<EditCategoryCommandHandler> logger;

        public EditCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            ICurrentUser currentUser,
            ILogger<EditCategoryCommandHandler> logger)
        {
            this.categoryRepository = categoryRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            EditCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await this.categoryRepository.Find(
                request.Id,
                cancellationToken);

            if (findResult.IsFailure)
                return findResult;

            var category = findResult.Value;

            category.Update(request.Name, request.Description)
                    .SetStatus(request.IsActive);

            await this.categoryRepository.Save(category, cancellationToken);

            this.logger.LogInformation(
                "Category updated. ActorUserId: {ActorUserId}, CategoryId: {CategoryId}",
                this.currentUser.UserId,
                category.Id);

            return Result.Success();
        }
    }
}
