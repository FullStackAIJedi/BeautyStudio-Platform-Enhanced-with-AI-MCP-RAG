namespace Salon.Application.Services.Queries.Details
{  
    using MediatR;
    using SharedKernel.Results;

    public class ServiceDetailsQuery : IRequest<Result<ServiceDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
