namespace Salon.Domain.Factories.Services
{ 
    using Salon.Domain.Models.Services;
    using SharedKernel.Domain.Abstractions;

    public interface IServiceFactory : IFactory<Service>
    {
        IServiceFactory WithName(string name);
        IServiceFactory WithDescription(string description);
        IServiceFactory WithCategory(int categoryId); 

        Service Build();
    }
}