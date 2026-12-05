using Microsoft.Extensions.DependencyInjection;
using ShipApi.Application.Trips;
using ShipApi.Application.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<TripService>();
            services.AddScoped<AuthService>();
            return services;
        }
    }
}
