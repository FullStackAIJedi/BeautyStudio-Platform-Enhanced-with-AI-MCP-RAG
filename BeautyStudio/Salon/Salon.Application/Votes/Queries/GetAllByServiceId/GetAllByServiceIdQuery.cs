namespace Salon.Application.Votes.Queries.GetAllByServiceId
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetAllByServiceIdQuery : IRequest<Result<int>>
    {
        public int ServiceId { get; set; }
    }
}
