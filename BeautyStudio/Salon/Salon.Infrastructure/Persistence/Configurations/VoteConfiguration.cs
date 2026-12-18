namespace Salon.Infrastructure.Persistence.Configurations
{ 
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Salon.Domain.Models.Appointments;
    using Salon.Domain.Models.Votes;

    internal class VoteConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Score).IsRequired();
            builder.Property(v => v.Message).HasMaxLength(500);

            builder.HasOne<Appointment>().WithMany().HasForeignKey(v => v.AppointmentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(v => v.AppointmentId).IsUnique();

            builder.HasIndex(v => v.ServiceId);
            builder.HasIndex(v => v.EmployeeId);
        }
    }
}
