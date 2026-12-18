namespace Salon.Application.Categories.Commands.Create
{ 
    using MediatR;
    using SharedKernel.Results;

    public class CreateCategoryCommand 
        : IRequest<Result<CreateCategoryOutputModel>>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }
}
