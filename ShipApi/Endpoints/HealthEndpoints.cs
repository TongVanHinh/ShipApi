using ShipApi.Infrastructure.Persistence;

namespace ShipApi.Endpoints
{
    public static class HealthEndpoints
    {
        public static void MapHealthEndpoints(this IEndpointRouteBuilder app) =>
            app.MapGet("/api/health", async (AppDbContext db) =>
                await db.Database.CanConnectAsync()
                    ? Results.Ok(new { status = "ok", database = "connected" })
                    : Results.Problem("Không kết nối được cơ sở dữ liệu"));
    }
}
