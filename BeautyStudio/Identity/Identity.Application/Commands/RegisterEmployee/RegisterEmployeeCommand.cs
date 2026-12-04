namespace Identity.Application.Commands.RegisterEmployee
{
    using SharedKernel.Results;
    using MediatR;

    public class RegisterEmployeeCommand : UserInputModel, IRequest<Result<RegisterEmployeeOutputModel>>
    { }
}
