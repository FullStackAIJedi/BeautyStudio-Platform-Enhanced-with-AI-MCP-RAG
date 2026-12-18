namespace Salon.Domain.Factories.Services
{
    using Salon.Domain.Models.Services;

    public class ServiceFactory : IServiceFactory
    {
        private string name = default!;
        private string description = default!;
        private int categoryId;
        private int locationId;

        public IServiceFactory WithName(string name) { this.name = name; return this; }
        public IServiceFactory WithDescription(string description) { this.description = description; return this; }
        public IServiceFactory WithCategory(int categoryId) { this.categoryId = categoryId; return this; } 

        public Service Build()
            => new Service(this.name, this.description, this.categoryId);
    }
}