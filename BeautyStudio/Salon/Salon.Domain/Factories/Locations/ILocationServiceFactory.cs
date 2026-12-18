namespace Salon.Domain.Factories.Locations
{
    using Salon.Domain.Models.Locations;
    using Salon.Domain.Models.Services; 

    public interface ILocationServiceFactory
    {
        ILocationServiceFactory WithLocation(int locationId); 
        ILocationServiceFactory WithService(Service service); 
        ILocationServiceFactory WithPrice(decimal price); 
        ILocationServiceFactory WithDuration(int durationMinutes);
        ILocationServiceFactory WithIsAvailable(bool isAvailable);
        LocationService Build();
    }
}
