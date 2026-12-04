namespace Identity.Application.Queries.GetCurrentUser
{ 
    using MediatR;
    using SharedKernel.Results;

    public class GetCurrentUserQuery : IRequest<Result<CurrentUserOutputModel>>
    {
    }
}
