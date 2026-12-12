namespace Identity.Application.Commands.EditProfile
{
    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results; 

    public class EditProfileCommandHandler : 
        IRequestHandler<EditProfileCommand, Result>
    {
        private readonly IIdentity identity;
        public EditProfileCommandHandler(IIdentity identity)
        {
            this.identity = identity;
        }

        public async Task<Result> Handle(
            EditProfileCommand request,
            CancellationToken cancellationToken)
        { 
            var result = await identity.EditProfile(
                request.UserId,
                request.FirstName,
                request.LastName,
                request.Avatar,
                request.Email,
                request.PhoneNumber,
                request.UserName); 

            return result;
        }
    }
} 
