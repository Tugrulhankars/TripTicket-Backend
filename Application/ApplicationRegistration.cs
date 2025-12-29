using Application.Features.Bus.Mappings;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Application;

public static class ApplicationRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Tek parametre: Sadece Assembly
        services.AddAutoMapper(cfg =>
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            cfg.AddProfile<BusMapping>();
        });



        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        return services;
    }
}
