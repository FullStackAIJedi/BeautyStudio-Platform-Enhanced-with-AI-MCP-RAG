namespace Salon.Application.Votes.Queries.GetAllByEmployeeId
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetAllByEmployeeIdQuery : IRequest<Result<int>>
    {
        public int EmployeeId { get; set; }
    }
}
