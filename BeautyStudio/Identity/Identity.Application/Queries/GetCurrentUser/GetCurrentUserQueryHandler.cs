namespace Identity.Application.Queries.GetCurrentUser
{ 
    using Identity.Application.Users;
    using MediatR;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class GetCurrentUserQueryHandler 
        : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserOutputModel>>
    {
        private readonly ICurrentUser currentUser;
        private readonly IUserRepository userRepository;

        public GetCurrentUserQueryHandler(
            ICurrentUser currentUser, 
            IUserRepository userRepository)
        {
            this.currentUser = currentUser;
            this.userRepository = userRepository;
        }

        public async Task<Result<CurrentUserOutputModel>> Handle(
            GetCurrentUserQuery request, 
            CancellationToken cancellationToken)
        {
            var user = await this.userRepository.Find(
                currentUser.UserId, 
                cancellationToken);
            if (user == null)
                return Result<CurrentUserOutputModel>
                    .Failure(Error.NotFound("User.NotFound", "User not found."));

            return Result<CurrentUserOutputModel>
                .Success(new CurrentUserOutputModel(user));
        }
    }
}
