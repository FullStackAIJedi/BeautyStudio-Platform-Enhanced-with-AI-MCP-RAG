namespace Salon.Infrastructure.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    using Salon.Domain.Models;
    using Salon.Domain.Models.Employees; 
    using EmployeeService = Domain.Models.Employees.EmployeeService;

    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(ModelConstants.Employee.MaxNameLength);

            builder.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(ModelConstants.Employee.MaxNameLength);

            builder.Property(e => e.Bio)
                .HasMaxLength(1000);

            builder.Property(e => e.ProfilePhotoUrl)
                .HasMaxLength(500); 

            builder.Property(e => e.LocationId).IsRequired();
            builder.HasOne(e => e.Location)
                .WithMany(l => l.Employees)
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.LocationId);

            builder.HasIndex(e => e.UserId).IsUnique();
            builder.HasIndex(e => e.RoleId);
            builder.HasIndex(e => e.IsVisibleInBooking); 

            builder
                .HasMany(e => e.Services)
                .WithOne(es => es.Employee)
                .HasForeignKey(es => es.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(e => e.Certifications)
                .WithOne(c => c.Employee)
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(e => e.Skills)
                .WithOne(c => c.Employee)
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(e => e.Skills)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation(e => e.Certifications)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
