namespace Salon.Domain.Models.Employees
{
    using Salon.Domain.Exceptions;
    using Salon.Domain.Models.Locations;
    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class Employee : Entity<int>, IAggregateRoot
    {
        private readonly HashSet<EmployeeSkill> skills;
        private readonly HashSet<EmployeeCertification> certifications;
        private readonly HashSet<EmployeeService> services;

        internal Employee(
            int userId,
            string firstName,
            string lastName,
            int roleId,
            string email, 
            string phoneNumber,
            int locationId,

            int experienceYears = 0,
            int employmentStatus = 1,
            int points = 0,
            bool canReceiveAppointments = true,
            bool isVisibleInBooking = true, 

             
            string? bio = null,
            string? profilePhotoUrl = null,  
            string? userName = null 
            )
        {
            this.Validate(
                firstName, 
                lastName, 
                roleId);

            this.UserId = userId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.RoleId = roleId;

            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.ExperienceYears = experienceYears;
            this.EmploymentStatus = employmentStatus;
            this.Points = points;
            this.CanReceiveAppointments = canReceiveAppointments;
            this.IsVisibleInBooking = isVisibleInBooking;

            this.LocationId = locationId;
            this.Bio = bio;
            this.ProfilePhotoUrl = profilePhotoUrl;
            this.UserName = userName;

            this.skills = new HashSet<EmployeeSkill>();
            this.certifications = new HashSet<EmployeeCertification>();
            this.services = new HashSet<EmployeeService>();
        }

        private Employee()
        {
            this.FirstName = default!;
            this.LastName = default!;
            this.skills = new HashSet<EmployeeSkill>();
            this.certifications = new HashSet<EmployeeCertification>();
            this.services = new HashSet<EmployeeService>();
        }

        public int LocationId { get; private set; }
        public string? Bio { get; private set; }
        public string? ProfilePhotoUrl { get; private set; }

        public string Email { get; private set; }
        public string? UserName { get; private set; }
        public string PhoneNumber { get; private set; }

        public int UserId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public int RoleId { get; private set; } 
        public int ExperienceYears { get; private set; }
        public int EmploymentStatus { get; private set; }
        public bool CanReceiveAppointments { get; private set; }
        public bool IsVisibleInBooking { get; private set; }
        public int Points { get; private set; }

        public Location Location { get; private set; } = default!;

        public IReadOnlyCollection<EmployeeService> Services
            => services.ToList().AsReadOnly();

        public IReadOnlyCollection<EmployeeSkill> Skills
            => skills.ToList().AsReadOnly();

        public IReadOnlyCollection<EmployeeCertification> Certifications 
            => certifications.ToList().AsReadOnly();

        public void Update(
            string? firstName,
            string? lastName,
            string? bio,
            string? email, 
            string? userName,
            string? phoneNumber,
            string? profilePhotoUrl,
            int? experienceYears,
            int? employmentStatus,
            bool? canReceiveAppointments,
            bool? isVisibleInBooking)
        {
            if (firstName is not null)
            {
                ValidateName(firstName, nameof(FirstName));
                FirstName = firstName;
            }

            if (lastName is not null)
            {
                ValidateName(lastName, nameof(LastName));
                LastName = lastName;
            }

            if (bio is not null)
                Bio = bio;


            if (email is not null)
                Email = email;
              
            if (userName is not null)
                UserName = userName;

            if (phoneNumber is not null)
                PhoneNumber = phoneNumber;

            if (profilePhotoUrl is not null)
                ProfilePhotoUrl = profilePhotoUrl;


            if (experienceYears.HasValue)
                ExperienceYears = experienceYears.Value;

            if (employmentStatus.HasValue)
                EmploymentStatus = employmentStatus.Value;

            if (canReceiveAppointments.HasValue)
                CanReceiveAppointments = canReceiveAppointments.Value;

            if (isVisibleInBooking.HasValue)
                IsVisibleInBooking = isVisibleInBooking.Value;
        }

        public void ChangeRole(int roleId)
        {
            Guard.AgainstOutOfRange<InvalidEmployeeException>(roleId, 1, 10, nameof(RoleId));
            RoleId = roleId;
        }

        public void ChangeLocation(int locationId)
        {
            LocationId = locationId;
        }

        public void AdjustPoints(
            int delta, 
            int reason, 
            string? description, 
            int createdByUserId)
        {
            Points += delta;
        }

        public void AddSkill(EmployeeSkill skill) 
            => skills.Add(skill);

        public void AddCertification(EmployeeCertification cert) 
            => certifications.Add(cert);

        private void Validate(
            string firstName, 
            string lastName, 
            int roleId)
        {
            ValidateName(firstName, nameof(FirstName));
            ValidateName(lastName, nameof(LastName));
            Guard.AgainstOutOfRange<InvalidEmployeeException>(roleId, 1, 10, nameof(RoleId));
        }

        private void ValidateName(
            string name, 
            string propertyName)
                => Guard.ForStringLength<InvalidEmployeeException>(
                    name,
                    ModelConstants.Employee.MinNameLength,
                    ModelConstants.Employee.MaxNameLength,
                    propertyName); 
    }
}
