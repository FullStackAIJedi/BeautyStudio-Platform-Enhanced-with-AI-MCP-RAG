namespace Identity.Application.Commands.VerifyPhone
{
    using MediatR;
    using SharedKernel.Results;

    public class VerifyPhoneCommand : IRequest<Result>
    {
        public int UserId { get; set; }
    }
}
