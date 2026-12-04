namespace Salon.Application.Votes.Queries.GetScoreByServiceForEmployeeId
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetScoreByServiceForEmployeeIdQuery : IRequest<Result<int>>
    {
        public int ServiceId { get; set; }
        public int EmployeeId { get; set; }
    }
}
