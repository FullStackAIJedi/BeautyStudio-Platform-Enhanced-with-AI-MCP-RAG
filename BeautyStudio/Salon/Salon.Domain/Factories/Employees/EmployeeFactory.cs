namespace Salon.Domain.Factories.Employees
{
    using Salon.Domain.Models.Employees;

    public class EmployeeFactory : IEmployeeFactory
    {
        private int userId;
        private int roleId;
        private int locationId;  

        private string firstName = default!;
        private string lastName = default!;
        private string email = default!;
        private string phoneNumber = default!;

        private int experienceYears = 0;
        private int employmentStatus = 1;
        private bool canReceiveAppointments = true;
        private bool isVisibleInBooking = true;
        private int points = 0;

        private string? bio;
        private string? profilePhotoUrl;
        private string? userName;

        public IEmployeeFactory WithUserId(int userId)
        {
            this.userId = userId;
            return this;
        }

        public IEmployeeFactory WithFirstName(string firstName)
        {
            this.firstName = firstName;
            return this;
        }

        public IEmployeeFactory WithLastName(string lastName)
        {
            this.lastName = lastName;
            return this;
        }

        public IEmployeeFactory WithEmail(string email)
        {
            this.email = email;
            return this;
        }

        public IEmployeeFactory WithPhoneNumber(string phoneNumber)
        {
            this.phoneNumber = phoneNumber;
            return this;
        }

        public IEmployeeFactory WithUserName(string userName)
        {
            this.userName = userName;
            return this;
        }

        public IEmployeeFactory WithRoleId(int roleId)
        {
            this.roleId = roleId;
            return this;
        }

        public IEmployeeFactory WithLocationId(int locationId)  
        {
            this.locationId = locationId;
            return this;
        }

        public IEmployeeFactory WithBio(string? bio)
        {
            this.bio = bio;
            return this;
        }

        public IEmployeeFactory WithProfilePhotoUrl(string? profilePhotoUrl)
        {
            this.profilePhotoUrl = profilePhotoUrl;
            return this;
        }

        public IEmployeeFactory WithExperienceYears(int experienceYears)
        {
            this.experienceYears = experienceYears;
            return this;
        }

        public IEmployeeFactory WithEmploymentStatus(int employmentStatus)
        {
            this.employmentStatus = employmentStatus;
            return this;
        }

        public IEmployeeFactory WithCanReceiveAppointments(bool canReceiveAppointments)
        {
            this.canReceiveAppointments = canReceiveAppointments;
            return this;
        }

        public IEmployeeFactory WithIsVisibleInBooking(bool isVisibleInBooking)
        {
            this.isVisibleInBooking = isVisibleInBooking;
            return this;
        }

        public IEmployeeFactory WithPoints(int points)
        {
            this.points = points;
            return this;
        }

        public Employee Build()
            => new Employee(
                this.userId,
                this.firstName,
                this.lastName,
                this.roleId,
                this.email,
                this.phoneNumber,
                this.locationId,         
                this.experienceYears,      
                this.employmentStatus,
                this.points,
                this.canReceiveAppointments,
                this.isVisibleInBooking,
                this.bio,
                this.profilePhotoUrl,
                this.userName
            );
    }
}