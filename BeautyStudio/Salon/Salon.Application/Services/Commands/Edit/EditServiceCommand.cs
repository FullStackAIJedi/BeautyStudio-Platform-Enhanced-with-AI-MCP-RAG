namespace Salon.Application.Services.Commands.Edit
{ 
    using MediatR;
    using Salon.Application.Services.Commands.Common;
    using SharedKernel.Results;

    public class EditServiceCommand : ServiceCommand<EditServiceCommand>, IRequest<Result>
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
