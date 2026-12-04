namespace Identity.Application.Commands.LoginUser
{  
    using MediatR;
    using SharedKernel.Results;

    public class LoginUserCommand : LoginUserModel, IRequest<Result<LoginSuccessModel>>
    { }
}
