namespace Salon.Infrastructure.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    using Salon.Domain.Models.Appointments;
    using Salon.Domain.Models.Clients;
    using Salon.Domain.Models.Employees;
    using Salon.Domain.Models.Locations;
    using Salon.Domain.Models.Services;

    internal class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Notes)
                .HasMaxLength(1000);

            builder.HasOne<Location>().WithMany().HasForeignKey(a => a.LocationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Service>().WithMany().HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Employee>().WithMany().HasForeignKey(a => a.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Client>().WithMany().HasForeignKey(a => a.ClientId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<LocationService>().WithMany().HasForeignKey(a => a.LocationServiceId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.LocationId).IsRequired();
            builder.HasIndex(a => a.LocationId);
            builder.HasIndex(a => new { a.LocationId, a.StartAt });

            builder.HasIndex(a => a.ClientId);
            builder.HasIndex(a => a.EmployeeId);
            builder.HasIndex(a => a.StartAt);
            builder.HasIndex(a => new { a.EmployeeId, a.StartAt });
        }
    }
}
