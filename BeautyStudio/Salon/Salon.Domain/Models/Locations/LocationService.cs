namespace Salon.Domain.Models.Locations
{
    using Salon.Domain.Exceptions;
    using Salon.Domain.Models.Services;

    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class LocationService : Entity<int>, IAggregateRoot
    {
        internal LocationService(
            int locationId,
            int serviceId,
            decimal price,
            int durationMinutes,
            bool isAvailable = true)
        {
            Validate(price, durationMinutes);

            LocationId = locationId;
            ServiceId = serviceId;
            Price = price;
            DurationMinutes = durationMinutes;
            IsAvailable = isAvailable;
        }

        private LocationService()
        {
        }

        public int LocationId { get; private set; } 
        public int ServiceId { get; private set; } 
        public decimal Price { get; private set; } 
        public int DurationMinutes { get; private set; } 
        public bool IsAvailable { get; private set; } 
        public Location Location { get; private set; } = default!; 
        public Service Service { get; private set; } = default!;

 

        public void Update(
            decimal? price,
            int? durationMinutes)
        {
            if (price.HasValue)
            {
                ValidatePrice(price.Value);
                Price = price.Value;
            }

            if (durationMinutes.HasValue)
            {
                ValidateDuration(durationMinutes.Value);
                DurationMinutes = durationMinutes.Value;
            }
        }

        public void SetAvailability(bool isAvailable)
            => IsAvailable = isAvailable;

        public void ChangeLocation(int locationId)
            => LocationId = locationId;
        

        private void Validate(
            decimal price,
            int durationMinutes)
        {
            ValidatePrice(price);
            ValidateDuration(durationMinutes);
        }

        private void ValidatePrice(decimal price)
            => Guard.AgainstOutOfRange<InvalidLocationServiceException>(
                price,
                ModelConstants.LocationService.MinPrice,
                ModelConstants.LocationService.MaxPrice,
                nameof(Price));

        private void ValidateDuration(int durationMinutes)
            => Guard.AgainstOutOfRange<InvalidLocationServiceException>(
                durationMinutes,
                ModelConstants.LocationService.MinDuration,
                ModelConstants.LocationService.MaxDuration,
                nameof(DurationMinutes));
    }
}