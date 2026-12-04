namespace Salon.Application.Clients.Queries.MyClientProfile
{
     
    using MediatR;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class MyClientProfileQueryHandler : IRequestHandler<MyClientProfileQuery, Result<MyClientProfileOutputModel>>
    {
        private readonly IClientRepository clientRepository;
        private readonly ICurrentUser currentUser;

        public MyClientProfileQueryHandler(IClientRepository clientRepository, ICurrentUser currentUser)
        {
            this.clientRepository = clientRepository;
            this.currentUser = currentUser;
        }

        public async Task<Result<MyClientProfileOutputModel>> Handle(MyClientProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await this.clientRepository.FindByUserId(this.currentUser.UserId, cancellationToken);
            if (result.IsFailure) return Result<MyClientProfileOutputModel>.Failure(result.Errors.ToArray());

            return Result<MyClientProfileOutputModel>.Success(new MyClientProfileOutputModel(result.Value));
        }
    }
}
