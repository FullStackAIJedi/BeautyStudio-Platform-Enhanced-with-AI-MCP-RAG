namespace Salon.Domain.Models.Categories
{
    using Salon.Domain.Exceptions;

    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class Category : Entity<int>, IAggregateRoot
    {
        internal Category(
            string name, 
            string description, 
            bool isActive = true)
        {
            Validate(name, description);

            Name = name;
            Description = description;
            IsActive = isActive;
        }

        private Category()
        {
            Name = default!;
            Description = default!;
        }

        public string Name { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; }

        public Category Update(string name, string description)
        {
            Validate(name, description);
            Name = name;
            Description = description;
            return this;
        }

        public Category SetStatus(bool isActive)
        {
            IsActive = isActive;
            return this;
        }

        private void Validate(string name, string description)
        {
            Guard.ForStringLength<InvalidCategoryException>(
                name,
                ModelConstants.Category.MinNameLength,
                ModelConstants.Category.MaxNameLength,
                nameof(Name));

            Guard.ForStringLength<InvalidCategoryException>(
                description,
                ModelConstants.Category.MinDescriptionLength,
                ModelConstants.Category.MaxDescriptionLength,
                nameof(Description));
        }
    }
}
