namespace Salon.Domain.Factories.Locations
{
    using Salon.Domain.Models.Locations;
    using Salon.Domain.Models.Services;

    public class LocationServiceFactory : ILocationServiceFactory
    {
        private int locationId;
        private int serviceId;
        private Service service = default!;
        private decimal price;
        private int durationMinutes;
        private bool isAvailable = true;

        public ILocationServiceFactory WithLocation(int locationId)
        {
            this.locationId = locationId;
            return this;
        }

        public ILocationServiceFactory WithService(Service service)
        {
            this.service = service;
            this.serviceId = service.Id;  
            return this;
        }

        public ILocationServiceFactory WithPrice(decimal price)
        {
            this.price = price;
            return this;
        }

        public ILocationServiceFactory WithDuration(int durationMinutes)
        {
            this.durationMinutes = durationMinutes;
            return this;
        }

        public ILocationServiceFactory WithIsAvailable(bool isAvailable)
        {
            this.isAvailable = isAvailable;
            return this;
        }

        public LocationService Build()
            => new LocationService(
                this.locationId,
                this.serviceId,  
                this.price,
                this.durationMinutes,
                this.isAvailable); 
    }
}