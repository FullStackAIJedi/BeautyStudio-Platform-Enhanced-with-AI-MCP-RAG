namespace Salon.Infrastructure.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    using Salon.Domain.Models.Locations;

    internal class LocationServiceConfiguration
        : IEntityTypeConfiguration<LocationService>
    {
        public void Configure(EntityTypeBuilder<LocationService> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);

            builder.Property(x => x.DurationMinutes)
                .IsRequired();

            builder.Property(x => x.IsAvailable)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.LocationId,
                x.ServiceId
            }).IsUnique(); 

            builder.HasIndex(x => x.LocationId);

            builder.HasIndex(x => x.ServiceId);

            builder.HasIndex(x => x.IsAvailable);

            builder.HasOne(x => x.Location)
                .WithMany(l => l.Services)
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Service)
                .WithMany(s => s.LocationServices)
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}