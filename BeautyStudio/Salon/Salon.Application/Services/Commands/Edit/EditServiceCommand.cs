namespace Salon.Application.Services.Commands.Edit
{
    using MediatR; 
    using SharedKernel.Results;

    public class EditServiceCommand : IRequest<Result>
    {
        public int Id { get; set; }
        public string? Name { get; set; } = default!;
        public string? Description { get; set; } = default!; 
        public int? CategoryId { get; set; }
        public int? LocationServiceId { get; init; } 
        public int? LocationId { get; set; }
        public decimal? Price { get; set; }
        public int? DurationMinutes { get; set; }
        public bool? IsAvailable { get; set; }
    }
}