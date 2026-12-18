namespace Salon.Domain.Models.Locations
{ 
    using Salon.Domain.Exceptions;
    using Salon.Domain.Models.Employees;

    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class Location : Entity<int>, IAggregateRoot
    {
        private readonly HashSet<LocationService> services;
        private readonly HashSet<Employee> employees;

        internal Location(
            string name,
            string address,
            string city,
            string country,
            string phone,
            string timeZone,
            string workingHours,
            bool isAvailable = true)
        {
            Validate(
                name, 
                address, 
                city, 
                country, 
                phone, 
                timeZone, 
                workingHours);

            Name = name;
            Address = address;
            City = city;
            Country = country;
            Phone = phone;
            TimeZone = timeZone;
            WorkingHours = workingHours;
            IsAvailable = isAvailable;
            CreatedAt = DateTime.UtcNow;

            services = new HashSet<LocationService>();
            employees = new HashSet<Employee>();
        }

        private Location()
        {
            Name = default!;
            Address = default!;
            City = default!;
            Country = default!;
            Phone = default!;
            TimeZone = default!;
            WorkingHours = default!;

            services = new HashSet<LocationService>();
            employees = new HashSet<Employee>();
        }

        public string Name { get; private set; }
        public string Address { get; private set; }
        public string City { get; private set; }
        public string Country { get; private set; }
        public string Phone { get; private set; }
        public string TimeZone { get; private set; }
        public string WorkingHours { get; private set; }   
        public bool IsAvailable { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public IReadOnlyCollection<LocationService> Services
            => services.ToList().AsReadOnly();

        public IReadOnlyCollection<Employee> Employees
            => employees.ToList().AsReadOnly();

        public Location UpdateName(string name)
        {
            ValidateName(name);
            Name = name;
            Touch();
            return this;
        }

        public Location UpdateAddress(
            string address, 
            string city, 
            string country)
        {
            ValidateAddress(address, city, country);
            Address = address;
            City = city;
            Country = country;
            Touch();
            return this;
        }

        public Location UpdateContact(string phone)
        {
            ValidatePhone(phone);
            Phone = phone;
            Touch();
            return this;
        }

        public Location UpdateWorkingHours(string workingHours)
        {
            ValidateWorkingHours(workingHours);
            WorkingHours = workingHours;
            Touch();
            return this;
        }

        public Location UpdateTimeZone(string timeZone)
        {
            ValidateTimeZone(timeZone);
            TimeZone = timeZone;
            Touch();
            return this;
        }

        public Location SetAvailability(bool isAvailable)
        {
            IsAvailable = isAvailable;
            Touch();
            return this;
        }

        private void Touch() => this.UpdatedAt = DateTime.UtcNow;
          
        private void Validate(
            string name, 
            string address, 
            string city, 
            string country,
            string phone, 
            string timeZone, 
            string workingHours)
        {
            ValidateName(name);
            ValidateAddress(address, city, country);
            ValidatePhone(phone);
            ValidateTimeZone(timeZone);
            ValidateWorkingHours(workingHours);
        }

        private void ValidateName(string name)
            => Guard.ForStringLength<InvalidLocationException>(
                name,
                ModelConstants.Location.MinNameLength,
                ModelConstants.Location.MaxNameLength,
                nameof(Name));

        private void ValidateAddress(
            string address, 
            string city, 
            string country)
        {
            Guard.ForStringLength<InvalidLocationException>(
                address,
                ModelConstants.Location.MinAddressLength,
                ModelConstants.Location.MaxAddressLength,
                nameof(Address));
            Guard.ForStringLength<InvalidLocationException>(
                city,
                ModelConstants.Location.MinCityLength,
                ModelConstants.Location.MaxCityLength,
                nameof(City));
            Guard.ForStringLength<InvalidLocationException>(
                country,
                ModelConstants.Location.MinCountryLength,
                ModelConstants.Location.MaxCountryLength,
                nameof(Country));
        }

        private void ValidatePhone(string phone)
            => Guard.ForStringLength<InvalidLocationException>(
                phone,
                ModelConstants.Location.MinPhoneLength,
                ModelConstants.Location.MaxPhoneLength,
                nameof(Phone));

        private void ValidateTimeZone(string timeZone)
            => Guard.ForStringLength<InvalidLocationException>(
                timeZone,
                ModelConstants.Location.MinTimeZoneLength,
                ModelConstants.Location.MaxTimeZoneLength,
                nameof(TimeZone));

        private void ValidateWorkingHours(string workingHours)
            => Guard.AgainstEmptyString<InvalidLocationException>(
                workingHours,
                nameof(WorkingHours));
    }
}
