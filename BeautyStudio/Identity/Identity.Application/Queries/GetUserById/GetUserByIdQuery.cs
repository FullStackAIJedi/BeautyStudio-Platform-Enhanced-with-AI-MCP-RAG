namespace Identity.Application.Queries.GetUserById
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetUserByIdQuery : IRequest<Result<UserDetailsOutputModel>>
    {
        public int UserId { get; set; }
    }
}
