namespace Identity.Application.Commands.RegisterClient
{
    using MediatR; 
    using SharedKernel.Results;

    public class RegisterClientCommand 
        : UserInputModel, IRequest<Result<RegisterClientOutputModel>>
    {
    }
}
