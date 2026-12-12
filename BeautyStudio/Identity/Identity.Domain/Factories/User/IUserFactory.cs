namespace Identity.Domain.Factories.User
{
    using Identity.Domain.Models;
    using SharedKernel.Domain.Abstractions;

    public interface IUserFactory : IFactory<ApplicationUser>
    {
        IUserFactory WithEmail(string email); 
        IUserFactory WithAvatar(string avatar);
        IUserFactory WithUserName(string userName);
        IUserFactory WithFirstName(string firstName);
        IUserFactory WithLastName(string lastName);
        IUserFactory WithPhoneNumber(string phoneNumber);
        IUserFactory WithPasswordHash(string passwordHash);
    }
}
