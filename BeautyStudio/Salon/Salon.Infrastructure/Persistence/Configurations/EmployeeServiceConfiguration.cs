//namespace Salon.Infrastructure.Persistence.Configurations
//{
//    using Microsoft.EntityFrameworkCore;
//    using Microsoft.EntityFrameworkCore.Metadata.Builders;

//    using Salon.Domain.Models.Employees;

//    internal class EmployeeServiceConfiguration
//        : IEntityTypeConfiguration<EmployeeService>
//    {
//        public void Configure(EntityTypeBuilder<EmployeeService> builder)
//        {
//            builder.HasKey(x => x.Id);

//            builder.HasIndex(x => new
//            {
//                x.EmployeeId,
//                x.ServiceId
//            }).IsUnique();

//            builder.HasOne(x => x.Employee)
//                .WithMany()
//                .HasForeignKey(x => x.EmployeeId)
//                .OnDelete(DeleteBehavior.Cascade);

//            builder.HasOne(x => x.Service)
//                .WithMany()
//                .HasForeignKey(x => x.ServiceId)
//                .OnDelete(DeleteBehavior.Restrict);
//        }
//    }
//}

namespace Salon.Infrastructure.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    using Salon.Domain.Models.Employees;

    internal class EmployeeServiceConfiguration
        : IEntityTypeConfiguration<EmployeeService>
    {
        public void Configure(EntityTypeBuilder<EmployeeService> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.EmployeeId,
                x.ServiceId
            }).IsUnique();

            builder.HasOne(x => x.Employee)
                .WithMany(e => e.Services)   
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Service)
                .WithMany()
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
             
            builder.Navigation(x => x.Employee)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation(x => x.Service)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}