namespace Salon.Application.Clients.Queries.MyClientProfile
{ 
    using MediatR;
    using SharedKernel.Results;

    public class MyClientProfileQuery : IRequest<Result<MyClientProfileOutputModel>>
    {
    }
}
