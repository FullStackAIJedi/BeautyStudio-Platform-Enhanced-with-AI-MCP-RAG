namespace Salon.Application.Services.Commands.Create;

using MediatR; 
using SharedKernel.Results;

public class CreateServiceCommand 
    : IRequest<Result<CreateServiceOutputModel>>
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int CategoryId { get; set; }
    public int LocationId { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsAvailable { get; set; }
}
