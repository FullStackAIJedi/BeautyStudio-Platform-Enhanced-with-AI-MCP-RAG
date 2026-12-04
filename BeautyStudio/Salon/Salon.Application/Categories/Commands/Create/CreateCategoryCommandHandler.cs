namespace Salon.Application.Categories.Commands.Create
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Domain.Factories.Categories;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<CreateCategoryOutputModel>>
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ICategoryFactory categoryFactory;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<CreateCategoryCommandHandler> logger;

        public CreateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            ICategoryFactory categoryFactory,
            ICurrentUser currentUser,
            ILogger<CreateCategoryCommandHandler> logger)
        {
            this.categoryRepository = categoryRepository;
            this.categoryFactory = categoryFactory;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<CreateCategoryOutputModel>> Handle(
            CreateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = this.categoryFactory
                .WithName(request.Name)
                .WithDescription(request.Description)
                .WithStatus(request.IsActive)
                .Build();

            await this.categoryRepository.Save(category, cancellationToken);

            this.logger.LogInformation(
                "Category created. ActorUserId: {ActorUserId}, CategoryId: {CategoryId}",
                this.currentUser.UserId,
                category.Id);

            return Result<CreateCategoryOutputModel>.Success(
                new CreateCategoryOutputModel(category.Id));
        }
    }
}
