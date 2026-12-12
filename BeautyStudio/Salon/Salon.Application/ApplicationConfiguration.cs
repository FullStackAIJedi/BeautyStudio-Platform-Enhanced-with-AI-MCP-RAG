namespace Salon.Application
{
    using System.Reflection;
    using Microsoft.Extensions.DependencyInjection;

    using MediatR;
    using FluentValidation;
  
    using Salon.Application.Common;
    using Salon.Application.Common.Behabiors;
    using Salon.Application.Common.Mapping;
    using Salon.Application.Employees.Services;

    using Salon.Domain.Factories.Employees.EmployeeSkillFactory;

    public static class ApplicationConfiguration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
            => services
                .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()))
                .AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>())
                .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly())
                .AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>))
                .AddTransient<IEmployeeSkillFactory, EmployeeSkillFactory>()
                .AddEventHandlers()
                .AddScoped<IEmployeeService, EmployeeService>();
                 

        private static IServiceCollection AddEventHandlers(this IServiceCollection services)
            => services
                .Scan(scan => scan
                    .FromCallingAssembly()
                    .AddClasses(classes => classes
                        .AssignableTo(typeof(IEventHandler<>)))
                    .AsImplementedInterfaces()
                    .WithTransientLifetime());
    }
}
