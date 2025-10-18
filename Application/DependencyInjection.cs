using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // MediatR handlers
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            });

            // Manual AutoMapper registration for 13.0.1
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                // This will scan the assembly for profiles
                cfg.AddMaps(Assembly.GetExecutingAssembly());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);  // <-- Register IMapper

            // FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}