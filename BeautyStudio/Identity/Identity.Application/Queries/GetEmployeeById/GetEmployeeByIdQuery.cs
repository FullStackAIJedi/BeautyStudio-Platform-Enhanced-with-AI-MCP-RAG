namespace Identity.Application.Queries.GetEmployeeById
{
    using MediatR;
    using SharedKernel.Results;

    public class GetEmployeeByIdQuery : IRequest<Result<DetailsOutputModel>>
    {
        public int UserId { get; set; }
    }
}
