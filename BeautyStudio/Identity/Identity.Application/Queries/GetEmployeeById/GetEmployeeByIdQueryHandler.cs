namespace Identity.Application.Queries.GetEmployeeById
{
    using MediatR;

    using Identity.Application.Users;
    using SharedKernel.Results;

    public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, Result<DetailsOutputModel>>
    {
        private readonly IUserRepository userRepository;

        public GetEmployeeByIdQueryHandler(IUserRepository userRepository) => this.userRepository = userRepository;

        public async Task<Result<DetailsOutputModel>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await this.userRepository.Find(request.UserId, cancellationToken);
            if (user == null)
                return Result<DetailsOutputModel>.Failure(Error.NotFound("Employee.NotFound", "Employee not found."));

            return Result<DetailsOutputModel>.Success(new DetailsOutputModel(user));
        }
    }
}
