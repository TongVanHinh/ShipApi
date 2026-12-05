using System.Security.Claims;
using ShipApi.Application.Trips;
using ShipApi.Domain.Entities;

namespace ShipApi.Endpoints;

public static class TripEndpoints
{
    private static int UserId(ClaimsPrincipal p) => int.Parse(p.FindFirst("sub")!.Value);

    public static void MapTripEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/trips").RequireAuthorization();

        group.MapGet("/", async (TripStatus? status, ClaimsPrincipal me, TripService s, CancellationToken ct) =>
            Results.Ok(await s.ListAsync(UserId(me), status, ct)));

        group.MapGet("/{id:int}", async (int id, ClaimsPrincipal me, TripService s, CancellationToken ct) =>
            await s.GetAsync(id, UserId(me), ct) is { } trip ? Results.Ok(trip) : Results.NotFound());

        group.MapPost("/", async (CreateTripRequest r, ClaimsPrincipal me, TripService s, CancellationToken ct) =>
        {
            var (trip, errors) = await s.CreateAsync(UserId(me), r, ct);
            return trip is null
                ? Results.ValidationProblem(errors)
                : Results.Created($"/api/trips/{trip.Id}", trip);
        });

        group.MapPost("/{id:int}/cancel", async (int id, ClaimsPrincipal me, TripService s, CancellationToken ct) =>
            await s.CancelAsync(id, UserId(me), ct) switch
            {
                CancelResult.Ok => Results.NoContent(),
                CancelResult.NotFound => Results.NotFound(),
                _ => Results.Conflict(new { message = "Chuyến này không thể hủy" })
            });
    }
}