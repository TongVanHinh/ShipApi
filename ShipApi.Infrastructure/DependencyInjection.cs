using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShipApi.Application.Auth;
using ShipApi.Application.Trips;
using ShipApi.Infrastructure.Persistence;
using ShipApi.Infrastructure.Zalo;

namespace ShipApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        string connectionString, string zaloSecretKey)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connectionString));
        services.AddScoped<ITripRepository, TripRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton(new ZaloOptions(zaloSecretKey));
        services.AddHttpClient<IZaloClient, ZaloClient>(c => c.Timeout = TimeSpan.FromSeconds(10));
        return services;
    }
}