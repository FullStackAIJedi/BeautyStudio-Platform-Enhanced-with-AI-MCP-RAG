namespace Salon.Application.Services.Commands.Create
{ 
    using MediatR;
    using Salon.Application.Services.Commands.Common;
    using SharedKernel.Results;

    public class CreateServiceCommand : ServiceCommand<CreateServiceCommand>, IRequest<Result<CreateServiceOutputModel>>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
