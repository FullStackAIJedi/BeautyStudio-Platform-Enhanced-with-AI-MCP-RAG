namespace Salon.Domain.Factories.Employees
{
    using Salon.Domain.Models.Employees;

    public interface IEmployeeFactory
    {
        IEmployeeFactory WithUserId(int userId); 
        IEmployeeFactory WithFirstName(string firstName); 
        IEmployeeFactory WithLastName(string lastName); 
        IEmployeeFactory WithPhoneNumber(string phoneNumber); 
        IEmployeeFactory WithEmail(string email); 
        IEmployeeFactory WithUserName(string userName); 
        IEmployeeFactory WithRoleId(int roleId); 
        IEmployeeFactory WithLocationId(int? locationId); 
        IEmployeeFactory WithBio(string? bio); 
        IEmployeeFactory WithProfilePhotoUrl(string? profilePhotoUrl);

        IEmployeeFactory WithExperienceYears(int experienceYears);
        IEmployeeFactory WithEmploymentStatus(int employmentStatus);
        IEmployeeFactory WithCanReceiveAppointments(bool canReceiveAppointments);
        IEmployeeFactory WithIsVisibleInBooking(bool isVisibleInBooking);
        IEmployeeFactory WithPoints(int points);

        Employee Build();
    }
}