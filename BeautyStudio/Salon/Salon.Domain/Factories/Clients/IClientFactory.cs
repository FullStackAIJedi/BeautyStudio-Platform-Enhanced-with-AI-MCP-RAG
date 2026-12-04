namespace Salon.Domain.Factories.Clients
{
    using Salon.Domain.Models.Clients;

    public interface IClientFactory
    {
        IClientFactory WithUserId(int userId);  
        IClientFactory WithFirstName(string firstName); 
        IClientFactory WithLastName(string lastName); 
        IClientFactory WithEmail(string? email); 
        IClientFactory WithPhone(string? phone);
        IClientFactory WithAvatar(string avatar);

        Client Build();
    }
}