namespace Salon.Domain.Models.Services
{ 
    using Salon.Domain.Exceptions;
    using Salon.Domain.Models.Categories;
    using Salon.Domain.Models.Locations;
    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class Service : Entity<int>, IAggregateRoot
    {
        internal Service(
            string name,
            string description, 
            int categoryId)
        {
            Validate(
                name, 
                description);

            Name = name;
            Description = description;
            CategoryId = categoryId;
            IsActive = true;
        }

        private Service()
        {
            Name = default!;
            Description = default!;
        }

        public string Name { get; private set; }
        public string Description { get; private set; }
        public int CategoryId { get; private set; }
        public bool IsActive { get; private set; }

        public Category Category { get; private set; } = default!;

        public ICollection<LocationService> LocationServices { get; private set; } = new List<LocationService>();

        public void AddLocationService(LocationService locationService)
            => LocationServices.Add(locationService);

        public Service UpdateName(string name)
        {
            ValidateName(name);
            Name = name;
            return this;
        }

        public Service UpdateDescription(string description)
        {
            ValidateDescription(description);
            Description = description;
            return this;
        }

        public Service UpdateDuration(int duration)
        {
            Guard.AgainstOutOfRange<InvalidServiceException>(
                duration,
                ModelConstants.Service.MinDuration,
                ModelConstants.Service.MaxDuration);
            return this;
        }

        public Service UpdateCategory(int categoryId)
        {
            CategoryId = categoryId;
            return this;
        }

        public Service Activate()
        {
            IsActive = true;
            return this;
        }

        public Service Deactivate()
        {
            IsActive = false;
            return this;
        }

        private void Validate(
            string name, 
            string description)
        {
            ValidateName(name);
            ValidateDescription(description); 
        }

        private void ValidateName(string name)
            => Guard.ForStringLength<InvalidServiceException>(
                name,
                ModelConstants.Service.MinNameLength,
                ModelConstants.Service.MaxNameLength,
                nameof(Name));

        private void ValidateDescription(string description)
            => Guard.ForStringLength<InvalidServiceException>(
                description,
                ModelConstants.Service.MinDescriptionLength,
                ModelConstants.Service.MaxDescriptionLength,
                nameof(Description));
    }
}
