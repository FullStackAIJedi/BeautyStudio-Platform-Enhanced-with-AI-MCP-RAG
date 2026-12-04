namespace Salon.Domain.Factories.Clients
{
    using Salon.Domain.Models.Clients;

    public class ClientFactory : IClientFactory
    {
        private int userId;
        private string firstName = default!;
        private string lastName = default!;
        private string? email;
        private string? phone;
        private string avatar = default!;

        public IClientFactory WithUserId(int userId)
        {
            this.userId = userId;
            return this;
        }

        public IClientFactory WithFirstName(string firstName)
        {
            this.firstName = firstName;
            return this;
        }
        public IClientFactory WithAvatar(string avatar) 
        { 
            this.avatar = avatar; 
            return this; 
        }

        public IClientFactory WithLastName(string lastName)
        {
            this.lastName = lastName;
            return this;
        }

        public IClientFactory WithEmail(string? email)
        {
            this.email = email;
            return this;
        }

        public IClientFactory WithPhone(string? phone)
        {
            this.phone = phone;
            return this;
        }

        public Client Build()
            => new Client(
                this.userId,
                this.firstName,
                this.lastName,
                this.avatar,
                this.email,
                this.phone);
    }
}