namespace Identity.Application.Commands.VerifyEmail
{
    using MediatR;
    using SharedKernel.Results;

    public class VerifyEmailCommand : IRequest<Result>
    {
        public int UserId { get; set; }
    }
}