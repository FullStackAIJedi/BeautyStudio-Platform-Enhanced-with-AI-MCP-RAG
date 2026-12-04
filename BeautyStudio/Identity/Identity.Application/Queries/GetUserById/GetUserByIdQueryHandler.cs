namespace Identity.Application.Queries.GetUserById
{ 
    using Identity.Application.Users;
    using MediatR;
    using SharedKernel.Results;

    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailsOutputModel>>
    {
        private readonly IUserRepository userRepository;

        public GetUserByIdQueryHandler(IUserRepository userRepository) => this.userRepository = userRepository;

        public async Task<Result<UserDetailsOutputModel>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await this.userRepository.Find(request.UserId, cancellationToken);
            if (user == null)
                return Result<UserDetailsOutputModel>.Failure(Error.NotFound("User.NotFound", "User not found."));

            return Result<UserDetailsOutputModel>.Success(new UserDetailsOutputModel(user));
        }
    }
}
